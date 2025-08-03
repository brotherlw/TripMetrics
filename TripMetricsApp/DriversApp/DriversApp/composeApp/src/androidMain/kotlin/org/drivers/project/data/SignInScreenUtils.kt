package org.drivers.project.data

import android.app.Activity.RESULT_OK
import android.widget.Toast
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.IntentSenderRequest
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.padding
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.lifecycle.LifecycleOwner
import androidx.lifecycle.lifecycleScope
import androidx.lifecycle.viewmodel.compose.viewModel
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.navigation.NavHostController
import com.google.android.gms.auth.api.identity.Identity
import kotlinx.coroutines.launch
import org.drivers.project.Routes
import org.drivers.project.SignInResult
import org.drivers.project.data.GSignIn.GoogleAuthClient

@Composable
fun rememberGoogleAuthClient(): GoogleAuthClient {
    val context = LocalContext.current
    return remember {
        GoogleAuthClient(
            context = context,
            oneTapClient = Identity.getSignInClient(context),
        )
    }
}

@Composable
fun googleSignInHandler(
    googleAuthClient: GoogleAuthClient,
    lifecycleOwner: LifecycleOwner,
    onSignInResult: (SignInResult) -> Unit
): (IntentSenderRequest.Builder.() -> Unit) -> Unit {
    val launcher = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.StartIntentSenderForResult(),
        onResult = { result ->
            if (result.resultCode == RESULT_OK) {
                lifecycleOwner.lifecycleScope.launch {
                    val signInResult = googleAuthClient.signInWithIntent(
                        intent = result.data ?: return@launch
                    )
                    onSignInResult(signInResult)
                }
            }
        }
    )
    return { builderBlock ->
        lifecycleOwner.lifecycleScope.launch {
            val signInIntentSender = googleAuthClient.signIn()
            launcher.launch(
                IntentSenderRequest.Builder(
                    signInIntentSender ?: return@launch
                ).apply(builderBlock).build()
            )
        }
    }
}

@Composable
fun SignInScreenWrapper(
    googleAuthClient: GoogleAuthClient,
    lifecycleOwner: LifecycleOwner,
    navController: NavHostController,
    innerPadding: PaddingValues,
    screen: @Composable (
        navController: NavHostController,
        modifier: Modifier,
        onGoogleClick: () -> Unit
    ) -> Unit
) {
    val viewModel = viewModel<SignInViewModel>()
    val state by viewModel.state.collectAsStateWithLifecycle()
    val context = LocalContext.current

    val onGoogleClick = googleSignInHandler(
        googleAuthClient = googleAuthClient,
        lifecycleOwner = lifecycleOwner,
        onSignInResult = { signInResult ->
            viewModel.onSignInResult(signInResult)
        }
    )

    LaunchedEffect(key1 = Unit) {
        if (googleAuthClient.getSignedInUser() != null) {
            navController.navigate(Routes.ProfileScreen)
        }
    }

    LaunchedEffect(key1 = state.isSignInSuccessful) {
        if (state.isSignInSuccessful) {
            Toast.makeText(
                context,
                "Signed in successfully",
                Toast.LENGTH_LONG
            ).show()
            navController.navigate(Routes.ProfileScreen)
            viewModel.resetState()
        }
    }

    screen(
        navController,
        Modifier.padding(innerPadding),
        { onGoogleClick {} }
    )
}
