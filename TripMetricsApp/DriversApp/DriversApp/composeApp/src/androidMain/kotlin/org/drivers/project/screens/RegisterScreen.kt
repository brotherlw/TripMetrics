package org.drivers.project.screens

import android.util.Log
import android.widget.Toast
import androidx.compose.foundation.ExperimentalFoundationApi
import androidx.compose.foundation.Image
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.text.input.TextFieldState
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.outlined.AccountCircle
import androidx.compose.material.icons.outlined.Check
import androidx.compose.material.icons.outlined.Email
import androidx.compose.material.icons.outlined.Lock
import androidx.compose.material3.Button
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.remember
import androidx.compose.runtime.rememberCoroutineScope
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.alpha
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.navigation.NavController
import com.google.firebase.Firebase
import com.google.firebase.auth.auth
import com.google.firebase.auth.UserProfileChangeRequest
import kotlinx.coroutines.launch
import kotlinx.coroutines.tasks.await
import org.drivers.project.R
import org.drivers.project.Routes
import org.drivers.project.UserData
import org.drivers.project.screens.design_system.MyTextField
import org.drivers.project.screens.design_system.AuthOptionsRow
import io.ktor.client.HttpClient
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.http.*
import io.ktor.util.*
import kotlinx.serialization.json.Json


@OptIn(ExperimentalFoundationApi::class, InternalAPI::class)
@Composable
fun RegisterScreen(
    navController: NavController,
    modifier: Modifier = Modifier,
    onGoogleClick: () -> Unit = {}
) {
    val scope = rememberCoroutineScope()
    val auth = remember { Firebase.auth }
    val emailState = remember { TextFieldState() }
    val passwordState = remember { TextFieldState() }
    val nameState = remember { TextFieldState() }

    val context = LocalContext.current

    Column(
        modifier = modifier
            .fillMaxSize()
            .padding(horizontal = 20.dp),
        verticalArrangement = Arrangement.SpaceAround
    ) {
        Column {
            Image(
                painter = painterResource(R.drawable.register),
                contentDescription = null,
                contentScale = ContentScale.FillHeight,
                modifier = Modifier
                    .fillMaxWidth()
                    .fillMaxWidth(0.25f)
            )

            Spacer(modifier = Modifier.height(16.dp))

            Text(
                text = "Register",
                fontWeight = FontWeight.SemiBold,
                fontSize = 30.sp
            )
        }

        AuthOptionsRow(
            onGoogleClick = onGoogleClick,
        )

        Text(
            text = "Or, register with...",
            fontSize = 15.sp,
            modifier = Modifier
                .align(Alignment.CenterHorizontally)
                .alpha(0.5f)
        )

        MyTextField(
            textFieldState = emailState,
            hint = "Email",
            leadingIcon = Icons.Outlined.Email,
            trailingIcon = Icons.Outlined.Check,
            keyboardType = KeyboardType.Email,
            modifier = Modifier.fillMaxWidth()
        )

        MyTextField(
            textFieldState = nameState,
            hint = "Name",
            leadingIcon = Icons.Outlined.AccountCircle,
            modifier = Modifier.fillMaxWidth()
        )

        MyTextField(
            textFieldState = passwordState,
            hint = "Password",
            leadingIcon = Icons.Outlined.Lock,
            isPassword = true,
            modifier = Modifier.fillMaxWidth()
        )

        Button(
            onClick = {
                val userEmail = emailState.text
                val userPassword = passwordState.text
                val userName = nameState.text
                scope.launch {
                    try {
                        auth.createUserWithEmailAndPassword(
                            userEmail.toString(),
                            userPassword.toString()
                        ).await()
                        val userId = auth.currentUser?.uid
                        if (userId != null) {
                            // Update Firebase profile with username
                            auth.currentUser?.updateProfile(
                                UserProfileChangeRequest.Builder()
                                    .setDisplayName(userName.toString())
                                    .build()
                            )?.await()

                            // Make sure profile is updated before proceeding
                            auth.currentUser?.reload()?.await()

                            Log.d("RegisterScreen", "Firebase profile updated with name: ${userName.toString()}")

                            try {
                                val client = HttpClient()
                                val response: HttpResponse = client.post("${context.getString(R.string.api_base_url_dev)}/api/users/check-or-create?code=${context.getString(R.string.api_base_key_dev)}") {
                                    contentType(ContentType.Application.Json)
                                    body = """
                                        {
                                            "U_Id": "$userId",
                                            "Name": "${userName.toString()}"
                                        }
                                    """.trimIndent()
                                }
                                Log.d("RegisterScreen", "API Response status: ${response.status}")
                            } catch (e: Exception) {
                                Log.e("RegisterScreen", "API Error: ${e.message}", e)
                            }

                            // Always show success message and navigate
                            Toast.makeText(context, "Registration successful!", Toast.LENGTH_SHORT).show()

                            try {
                                val userData = UserData(
                                    userId = userId, 
                                    username = userName.toString(), 
                                    profilePictureUrl = null
                                )
                                val userDataJson = Json.encodeToString(userData)
                                Log.d("RegisterScreen", "Navigating to ProfileScreen with userData: $userDataJson")
                                navController.navigate("${Routes.ProfileScreen}?userData=${userDataJson}")
                            } catch (e: Exception) {
                                Log.e("RegisterScreen", "Navigation Error: ${e.message}", e)
                                navController.navigate(Routes.ProfileScreen)
                            }
                        }
                    } catch (e: Exception) {
                        Log.e("RegisterScreen", "Registration Error: ${e.message}", e)
                        Toast.makeText(context, "Registration failed: ${e.message}", Toast.LENGTH_LONG).show()
                    }
                }
            },
            modifier = Modifier.fillMaxWidth()
        ) {
            Text(
                text = "Register",
                fontSize = 17.sp,
                modifier = Modifier.padding(vertical = 8.dp)
            )
        }

        Row(
            modifier = Modifier.align(Alignment.CenterHorizontally)
        ) {
            Text(
                text = "Already have an account? ",
                fontSize = 16.sp,
            )
            Text(
                text = "Login",
                fontSize = 16.sp,
                color = MaterialTheme.colorScheme.primary,
                modifier = Modifier.clickable { navController.navigate(Routes.LoginScreen) }
            )
        }

        Spacer(modifier = Modifier.height(1.dp))
    }
}
