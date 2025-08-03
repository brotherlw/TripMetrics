package org.drivers.project

import kotlin.test.Test
import kotlin.test.assertEquals
import kotlin.test.assertNull

class SignInResultTest {

    @Test
    fun testUserDataCreation() {
        val userData = UserData(
            userId = "123",
            username = "testuser",
            profilePictureUrl = "http://example.com/pic.jpg"
        )
        assertEquals("123", userData.userId)
        assertEquals("testuser", userData.username)
        assertEquals("http://example.com/pic.jpg", userData.profilePictureUrl)
    }

    @Test
    fun testUserDataDefaultProfilePictureUrl() {
        val userData = UserData(
            userId = "456",
            username = "anotheruser"
        )
        assertEquals("456", userData.userId)
        assertEquals("anotheruser", userData.username)
        assertNull(userData.profilePictureUrl)
    }

    @Test
    fun testSignInResultWithData() {
        val userData = UserData("789", "user3")
        val result = SignInResult(data = userData, errorMessage = null)
        assertEquals(userData, result.data)
        assertNull(result.errorMessage)
    }

    @Test
    fun testSignInResultWithError() {
        val result = SignInResult(data = null, errorMessage = "Invalid credentials")
        assertNull(result.data)
        assertEquals("Invalid credentials", result.errorMessage)
    }
}
