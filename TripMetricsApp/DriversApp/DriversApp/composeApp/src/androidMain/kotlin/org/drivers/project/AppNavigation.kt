package org.drivers.project

import android.widget.Toast
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Scaffold
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.platform.LocalContext
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.currentBackStackEntryAsState
import androidx.navigation.NavType
import androidx.navigation.navArgument
import org.drivers.project.screens.LoginScreen
import org.drivers.project.screens.RegisterScreen
import org.drivers.project.screens.ProfileScreen
import androidx.lifecycle.lifecycleScope
import androidx.lifecycle.compose.LocalLifecycleOwner
import kotlinx.coroutines.launch
import androidx.compose.ui.Modifier
import org.drivers.project.data.SignInScreenWrapper
import org.drivers.project.data.rememberGoogleAuthClient
import org.drivers.project.screens.HomeScreen
import org.drivers.project.screens.MapScreen
import org.drivers.project.screens.ui_elements.AppNavigationBar
import kotlinx.serialization.json.Json
import org.drivers.project.screens.LeaderboardScreen
import org.drivers.project.screens.AchievementsScreen
import org.drivers.project.screens.LeaderboardScreen


@Composable
fun AppNavigation(innerPadding: PaddingValues) {
    val googleAuthClient = rememberGoogleAuthClient()
    val lifecycleOwner = LocalLifecycleOwner.current
    val navController = rememberNavController()
    val context = LocalContext.current

    val bottomNavRoutes = listOf(
        Routes.HomeScreen,
        Routes.LeaderboardScreen,
        Routes.AchievementsScreen,
        Routes.MapScreen,
        Routes.ProfileScreen
    )
    val navBackStackEntry by navController.currentBackStackEntryAsState()
    val currentRoute = navBackStackEntry?.destination?.route

    // Function to check if current route should show bottom nav
    val shouldShowBottomNav = remember(currentRoute) {
        currentRoute?.let { route ->
            bottomNavRoutes.any { navRoute ->
                route == navRoute || route.startsWith("$navRoute?")
            }
        } ?: false
    }

    Scaffold(
        bottomBar = {
            if (shouldShowBottomNav) {
                AppNavigationBar(navController = navController, currentRoute = currentRoute)
            }
        }
    ) { scaffoldPadding ->
        NavHost(
            navController = navController,
            startDestination = Routes.LoginScreen,
            modifier = Modifier.padding(scaffoldPadding)
        ) {
            composable(Routes.LoginScreen) {
                SignInScreenWrapper(
                    googleAuthClient = googleAuthClient,
                    lifecycleOwner = lifecycleOwner,
                    navController = navController,
                    innerPadding = innerPadding,
                    screen = { nav, modifier, onGoogleClick ->
                        LoginScreen(nav, modifier, onGoogleClick)
                    }
                )
            }

            composable(Routes.RegisterScreen) {
                SignInScreenWrapper(
                    googleAuthClient = googleAuthClient,
                    lifecycleOwner = lifecycleOwner,
                    navController = navController,
                    innerPadding = innerPadding,
                    screen = { nav, modifier, onGoogleClick ->
                        RegisterScreen(
                            navController = nav,
                            modifier = modifier,
                            onGoogleClick = onGoogleClick
                        )
                    }
                )
            }

            composable (
                route = "${Routes.HomeScreen}?userId={userId}",
                arguments = listOf(
                    navArgument("userId") { type = NavType.StringType; nullable = true }
                )
            ){ backStackEntry ->
                val passedUserId = backStackEntry.arguments?.getString("userId")
                val userId = passedUserId ?: googleAuthClient.getSignedInUser()?.userId

                HomeScreen(
                    modifier = Modifier.padding(innerPadding),
                    userId = userId
                )
            }

            composable(
                route = "${Routes.LeaderboardScreen}?userId={userId}",
                arguments = listOf(
                    navArgument("userId") { type = NavType.StringType; nullable = true }
                )
            ) { backStackEntry ->
                val passedUserId = backStackEntry.arguments?.getString("userId")
                val userId = passedUserId ?: googleAuthClient.getSignedInUser()?.userId

                LeaderboardScreen(
                    userId = userId
                )
            }

            composable(
                route = "${Routes.AchievementsScreen}?userId={userId}",
                arguments = listOf(
                    navArgument("userId") { type = NavType.StringType; nullable = true }
                )
            ) { backStackEntry ->
                val passedUserId = backStackEntry.arguments?.getString("userId")
                val userId = passedUserId ?: googleAuthClient.getSignedInUser()?.userId

                AchievementsScreen(
                    modifier = Modifier.padding(innerPadding),
                    userId = userId
                )
            }

            composable(
                route = "${Routes.MapScreen}?userId={userId}",
                arguments = listOf(
                    navArgument("userId") { type = NavType.StringType; nullable = true }
                )
            ) { backStackEntry ->
                val passedUserId = backStackEntry.arguments?.getString("userId")
                val userId = passedUserId ?: googleAuthClient.getSignedInUser()?.userId
                
                MapScreen(
                    userId = userId
                )
            }

            composable(
                route = "${Routes.ProfileScreen}?userData={userData}",
                arguments = listOf(
                    navArgument("userData") { type = NavType.StringType; nullable = true }
                )
            ) { backStackEntry ->
                val userDataJson = backStackEntry.arguments?.getString("userData")
                val userData = if (userDataJson != null) {
                    try {
                        Json.decodeFromString<UserData>(userDataJson)
                    } catch (e: Exception) {
                        googleAuthClient.getSignedInUser()
                    }
                } else {
                    googleAuthClient.getSignedInUser()
                }
                ProfileScreen(
                    userData = userData,
                    onSignOut = {
                        lifecycleOwner.lifecycleScope.launch {
                            googleAuthClient.signOut()
                            Toast.makeText(
                                context,
                                "Signed out successfully",
                                Toast.LENGTH_LONG
                            ).show()
                            navController.popBackStack(Routes.LoginScreen, false)
                        }
                    }
                )
            }
        }
    }
}
