package org.drivers.project.data

import kotlinx.serialization.json.Json
import kotlin.test.Test
import kotlin.test.assertEquals
import kotlin.test.assertNull

class UserResponseTest {

    @Test
    fun testUserResponseCreation() {
        val user = UserResponse(
            U_Id = "123",
            Name = "Max Mustermann"
        )
        assertEquals("123", user.U_Id)
        assertEquals("Max Mustermann", user.Name)
        assertNull(user.DriverLogbooks)
        assertNull(user.UserAchievements)
        assertNull(user.FriendshipsAsUser1)
        assertNull(user.FriendshipsAsUser2)
    }

    @Test
    fun testUserResponseSerialization() {
        val user = UserResponse(
            U_Id = "456",
            Name = "Erika Musterfrau",
            DriverLogbooks = "logbooks",
            UserAchievements = "achievements"
        )
        val json = Json.encodeToString(UserResponse.serializer(), user)
        val deserialized = Json.decodeFromString(UserResponse.serializer(), json)
        assertEquals(user, deserialized)
    }
}
