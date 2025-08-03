package org.drivers.project.data

import kotlinx.serialization.Serializable

@Serializable
data class UserResponse(
    val U_Id: String,
    val Name: String,
    val DriverLogbooks: String? = null,
    val UserAchievements: String? = null,
    val FriendshipsAsUser1: String? = null,
    val FriendshipsAsUser2: String? = null
)
