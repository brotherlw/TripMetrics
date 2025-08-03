package org.drivers.project.data.GSignIn

import android.content.Context
import android.content.Intent
import android.content.IntentSender
import android.util.Log
import com.google.android.gms.auth.api.identity.BeginSignInRequest
import com.google.android.gms.auth.api.identity.BeginSignInRequest.GoogleIdTokenRequestOptions
import com.google.android.gms.auth.api.identity.SignInClient
import com.google.firebase.Firebase
import com.google.firebase.auth.auth
import kotlinx.coroutines.tasks.await
import org.drivers.project.R
import org.drivers.project.SignInResult
import kotlin.coroutines.cancellation.CancellationException
import com.google.firebase.auth.GoogleAuthProvider
import io.ktor.client.*
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.http.*
import io.ktor.util.InternalAPI
import org.drivers.project.UserData

class GoogleAuthClient(
    private val context: Context,
    private val oneTapClient: SignInClient
) {
    private val auth = Firebase.auth

    suspend fun signIn(): IntentSender? {
        val result = try {
            oneTapClient.beginSignIn(
                buildSignInRequest()
            ).await()
        } catch(e: Exception) {
            e.printStackTrace()
            if(e is CancellationException) throw e
            null
        }
        return result?.pendingIntent?.intentSender
    }

    @OptIn(InternalAPI::class)
    suspend fun signInWithIntent(intent: Intent): SignInResult {
        val credential = oneTapClient.getSignInCredentialFromIntent(intent)
        val googleIdToken = credential.googleIdToken
        val googleCredentials = GoogleAuthProvider.getCredential(googleIdToken, null)
        return try {
            val user = auth.signInWithCredential(googleCredentials).await().user

            // After successful sign-in, call the users/check-or-create API
            user?.let {
                try {
                    val client = HttpClient()
                    val response: HttpResponse = client.post("${context.getString(R.string.api_base_url_dev)}/api/users/check-or-create?code=${context.getString(R.string.api_base_key_dev)}") {
                        contentType(ContentType.Application.Json)
                        body = """
                            {
                                "U_Id": "${user.uid}",
                                "Name": "${user.displayName ?: "Google User"}"
                            }
                        """.trimIndent()
                    }
                    Log.d("GoogleAuthClient", "API response: ${response.status}")
                } catch (e: Exception) {
                    Log.e("GoogleAuthClient", "API Error: ${e.message}", e)
                    // Continue with sign-in process even if API call fails
                }
            }

            SignInResult(
                data = user?.run {
                    UserData(
                        userId = uid,
                        username = displayName,
                        profilePictureUrl = photoUrl?.toString()
                    )
                },
                errorMessage = null
            )
        } catch(e: Exception) {
            e.printStackTrace()
            if(e is CancellationException) throw e
            SignInResult(
                data = null,
                errorMessage = e.message
            )
        }
    }

    suspend fun signOut() {
        try {
            oneTapClient.signOut().await()
            auth.signOut()
        } catch(e: Exception) {
            e.printStackTrace()
            if(e is CancellationException) throw e
        }
    }

    fun getSignedInUser(): UserData? = auth.currentUser?.run {
        UserData (
            userId = uid,
            username = displayName ?: email,
            profilePictureUrl = photoUrl?.toString()
        )
    }

    //Begin SignInReqeust is deprecated
    private fun buildSignInRequest(): BeginSignInRequest {
        return BeginSignInRequest.Builder()
            .setGoogleIdTokenRequestOptions(
                GoogleIdTokenRequestOptions.builder()
                    .setSupported(true)
                    .setFilterByAuthorizedAccounts(false)
                    .setServerClientId(context.getString(R.string.web_client_id))
                    .build()
            )
            .setAutoSelectEnabled(true)
            .build()
    }
}
