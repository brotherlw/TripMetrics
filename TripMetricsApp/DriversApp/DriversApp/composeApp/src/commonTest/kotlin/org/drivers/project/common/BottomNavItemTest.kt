package org.drivers.project.common

import kotlin.test.Test
import kotlin.test.assertEquals
import kotlin.test.assertNull

class BottomNavItemTest {

    @Test
    fun testBottomNavItemCreation() {
        val item = BottomNavItem(
            title = "Test",
            selectedIcon = "selected",
            unselectedIcon = "unselected",
            hasNews = true,
            badgeCount = 3,
            route = "testRoute"
        )
        assertEquals("Test", item.title)
        assertEquals("selected", item.selectedIcon)
        assertEquals("unselected", item.unselectedIcon)
        assertEquals(true, item.hasNews)
        assertEquals(3, item.badgeCount)
        assertEquals("testRoute", item.route)
    }

    @Test
    fun testBottomNavItemDefaultBadgeCount() {
        val item = BottomNavItem(
            title = "Test",
            selectedIcon = "selected",
            unselectedIcon = "unselected",
            hasNews = false,
            route = "testRoute"
        )
        assertNull(item.badgeCount)
    }
}
