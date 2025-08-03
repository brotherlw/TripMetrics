package org.drivers.project.common


data class BottomNavItem(
    val title: String,
    val selectedIcon: Any,
    val unselectedIcon: Any,
    val hasNews: Boolean,
    val badgeCount: Int? = null,
    val route: String
)
