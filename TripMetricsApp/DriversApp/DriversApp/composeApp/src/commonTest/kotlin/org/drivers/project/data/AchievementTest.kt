package org.drivers.project.data

import kotlinx.serialization.json.Json
import kotlin.test.Test
import kotlin.test.assertEquals

class AchievementTest {

    @Test
    fun testAchievementCreation() {
        val achievement = Achievement(
            A_Id = 1,
            AchievementName = "Test",
            AchievementDescription = "Test Desc",
            AchievementPercentage = 50.0,
            CategoryId = 2,
            CategoryDescription = "Category"
        )
        assertEquals(1, achievement.A_Id)
        assertEquals("Test", achievement.AchievementName)
        assertEquals("Test Desc", achievement.AchievementDescription)
        assertEquals(50.0, achievement.AchievementPercentage)
        assertEquals(2, achievement.CategoryId)
        assertEquals("Category", achievement.CategoryDescription)
    }

    @Test
    fun testAchievementSerialization() {
        val achievement = Achievement(
            A_Id = 1,
            AchievementName = "Test",
            AchievementDescription = "Test Desc",
            AchievementPercentage = 75.0,
            CategoryId = 3,
            CategoryDescription = "Cat"
        )
        val json = Json.encodeToString(Achievement.serializer(), achievement)
        val deserialized = Json.decodeFromString(Achievement.serializer(), json)
        assertEquals(achievement, deserialized)
    }
}
