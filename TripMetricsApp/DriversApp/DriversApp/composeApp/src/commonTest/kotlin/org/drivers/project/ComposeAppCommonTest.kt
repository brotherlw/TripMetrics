package org.drivers.project

import org.drivers.project.data.SignInStateTest
import kotlin.test.Test
import org.drivers.project.data.AchievementTest
import org.drivers.project.common.BottomNavItemTest
import org.drivers.project.data.UserResponseTest

class ComposeAppCommonTest {

    @Test
    fun runAllCommonTests() {
        val signInResultTest = SignInResultTest()
        signInResultTest.testUserDataCreation()
        signInResultTest.testUserDataDefaultProfilePictureUrl()
        signInResultTest.testSignInResultWithData()
        signInResultTest.testSignInResultWithError()

        val signInStateTest = SignInStateTest()
        signInStateTest.testDefaultValues()
        signInStateTest.testCustomValues()

        val achievementTest = AchievementTest()
        achievementTest.testAchievementCreation()
        achievementTest.testAchievementSerialization()

        val bottomNavItemTest = BottomNavItemTest()
        bottomNavItemTest.testBottomNavItemCreation()
        bottomNavItemTest.testBottomNavItemDefaultBadgeCount()

        val userResponseTest = UserResponseTest()
        userResponseTest.testUserResponseCreation()
        userResponseTest.testUserResponseSerialization()
    }
}
