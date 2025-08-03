package org.drivers.project.screens

import android.util.Log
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
import io.ktor.client.HttpClient
import io.ktor.client.call.body
import io.ktor.client.request.get
import kotlinx.coroutines.launch
import kotlinx.coroutines.tasks.await
import kotlinx.serialization.json.Json
import org.drivers.project.R
import org.drivers.project.Routes
import org.drivers.project.screens.design_system.MyTextField
import org.drivers.project.screens.design_system.AuthOptionsRow
import org.drivers.project.UserData
import org.drivers.project.data.UserResponse

@OptIn(ExperimentalFoundationApi::class)
@Composable
fun LoginScreen(navController: NavController, modifier: Modifier = Modifier, onGoogleClick: () -> Unit) {
    val scope = rememberCoroutineScope()
    val auth = remember { Firebase.auth }
    val emailState = remember { TextFieldState() }
    val passwordState = remember { TextFieldState() }
    val context = LocalContext.current

    Column(
        modifier = modifier
            .fillMaxSize()
            .padding(horizontal = 20.dp),
        verticalArrangement = Arrangement.SpaceAround
    ) {
        Column {
            Image(
                painter = painterResource(R.drawable.login),
                contentDescription = null,
                contentScale = ContentScale.FillHeight,
                modifier = Modifier
                    .fillMaxWidth()
                    .fillMaxWidth(0.25f)
            )

            Spacer(modifier = Modifier.height(16.dp))

            Text(
                text = "Login",
                fontWeight = FontWeight.SemiBold,
                fontSize = 30.sp
            )
        }

        MyTextField(
            textFieldState = emailState,
            hint = "Email",
            leadingIcon = Icons.Outlined.Email,
            trailingIcon = Icons.Outlined.Check,
            keyboardType = KeyboardType.Email,
            modifier = Modifier.fillMaxWidth()
        )

        MyTextField(
            textFieldState = passwordState,
            hint = "Password",
            leadingIcon = Icons.Outlined.Lock,
            trailingText = "Forgot?",
            isPassword = true,
            modifier = Modifier.fillMaxWidth()
        )
        Button(
            onClick = {
                val userEmail = emailState.text
                val userPassword = passwordState.text
                scope.launch {
                    try {
                        auth.signInWithEmailAndPassword(
                            userEmail.toString(),
                            userPassword.toString()
                        ).await()
                        val userId = auth.currentUser?.uid
                        val client = HttpClient()
                        val responseText: String = client.get("${context.getString(R.string.api_base_url_dev)}/api/users/${userId}?code=${context.getString(R.string.api_base_key_dev)}").body()
                        val userResponse = Json.decodeFromString<UserResponse>(responseText)
                        val username = userResponse.Name
                        
                        // Firebase Profil aktualisieren
                        auth.currentUser?.updateProfile(
                            UserProfileChangeRequest.Builder()
                                .setDisplayName(username)
                                .build()
                        )?.await()
                        
                        Log.d("LoginScreen", "Username: $username")
                        
                        // Ensure we have the updated user info
                        auth.currentUser?.reload()?.await()
                        
                        val userData = UserData(userId = userId ?: "", username = username, profilePictureUrl = null)
                        val userDataJson = Json.encodeToString(userData)
                        navController.navigate("${Routes.ProfileScreen}?userData=${userDataJson}")
                    } catch (e: Exception) {
                        navController.navigate(Routes.RegisterScreen)
                    }
                }
            },
            modifier = Modifier.fillMaxWidth()
        ) {
            Text(
                text = "Login",
                fontSize = 17.sp,
                modifier = Modifier.padding(vertical = 8.dp)
            )
        }

        Text(
            text = "Or, login with...",
            fontSize = 15.sp,
            modifier = Modifier
                .align(Alignment.CenterHorizontally)
                .alpha(0.5f)
        )

        AuthOptionsRow(
            onGoogleClick = onGoogleClick,
            //onFacebookClick = { /* Handle Facebook sign-in */ },
            //onAppleClick = { /* Handle Apple sign-in */ }
        )

        Row(
            modifier = Modifier.align(Alignment.CenterHorizontally)
        ) {
            Text(
                text = "Don't have an account? ",
                fontSize = 16.sp,
            )
            Text(
                text = "Register",
                fontSize = 16.sp,
                color = MaterialTheme.colorScheme.primary,
                modifier = Modifier.clickable { navController.navigate(Routes.RegisterScreen) }
            )
        }

        Spacer(modifier = Modifier.height(1.dp))
    }
}
