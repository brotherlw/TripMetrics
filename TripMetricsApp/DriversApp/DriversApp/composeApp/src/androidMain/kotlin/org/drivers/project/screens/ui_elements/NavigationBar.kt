package org.drivers.project.screens.ui_elements

import androidx.compose.material3.*
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.*
import androidx.compose.material.icons.outlined.*
import androidx.compose.runtime.*
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.navigation.NavController
import org.drivers.project.Routes
import org.drivers.project.common.BottomNavItem


@Composable
fun AppNavigationBar(
    navController: NavController,
    currentRoute: String?
) {
    val items = listOf(
        BottomNavItem(
            title = "Home",
            selectedIcon = Icons.Filled.Home,
            unselectedIcon = Icons.Outlined.Home,
            hasNews = false,
            route = Routes.HomeScreen
        ),
        BottomNavItem(
            title = "Rang",
            selectedIcon = Icons.Filled.Person,
            unselectedIcon = Icons.Outlined.Person,
            hasNews = true,
            badgeCount = 5,
            route = Routes.LeaderboardScreen
        ),
        BottomNavItem(
            title = "Badges",
            selectedIcon = Icons.Filled.Star,
            unselectedIcon = Icons.Outlined.Star,
            hasNews = true,
            route = Routes.AchievementsScreen
        ),
        BottomNavItem(
            title = "Map",
            selectedIcon = Icons.Filled.LocationOn,
            unselectedIcon = Icons.Outlined.LocationOn,
            hasNews = false,
            route = Routes.MapScreen
        ),
        BottomNavItem(
            title = "Profile",
            selectedIcon = Icons.Filled.Settings,
            unselectedIcon = Icons.Outlined.Settings,
            hasNews = false,
            route = Routes.ProfileScreen
        )
    )

    NavigationBar {
        items.forEach { item ->
            val selected = when {
                // Handle routes with query parameters (like profile?userData=...)
                item.route == Routes.ProfileScreen || item.route == Routes.MapScreen || item.route == Routes.HomeScreen || item.route == Routes.AchievementsScreen || item.route == Routes.LeaderboardScreen ->
                    currentRoute == item.route || currentRoute?.startsWith("${item.route}?") == true
                // Standard exact route matching for other items
                else -> currentRoute == item.route
            }
            
            NavigationBarItem(
                selected = selected,
                onClick = {
                    if (!selected) {
                        navController.navigate(item.route) {
                            popUpTo(navController.graph.startDestinationId) { saveState = true }
                            launchSingleTop = true
                            restoreState = true
                        }
                    }
                },
                label = { Text(text = item.title) },
                alwaysShowLabel = false,
                icon = {
                    BadgedBox(
                        badge = {
                            if (item.badgeCount != null) {
                                Badge { Text(text = item.badgeCount.toString()) }
                            } else if (item.hasNews) {
                                Badge()
                            }
                        }
                    ) {
                        Icon(
                            imageVector = if (selected) item.selectedIcon as ImageVector else item.unselectedIcon as ImageVector,
                            contentDescription = item.title
                        )
                    }
                }
            )
        }
    }
}
