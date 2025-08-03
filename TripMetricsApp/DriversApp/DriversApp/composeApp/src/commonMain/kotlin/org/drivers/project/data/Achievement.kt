package org.drivers.project.data

import kotlinx.serialization.Serializable

@Serializable
data class Achievement(
    val A_Id: Int,
    val AchievementName: String,
    val AchievementDescription: String,
    val AchievementPercentage: Double,
    val CategoryId: Int,
    val CategoryDescription: String
)
