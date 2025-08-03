package org.drivers.project.data.online

import android.content.Context
import android.util.Log
import androidx.compose.runtime.MutableState
import io.ktor.client.*
import io.ktor.client.engine.cio.*
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.http.*
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.launch
import kotlinx.serialization.Serializable
import kotlinx.serialization.json.Json
import kotlinx.serialization.json.jsonObject
import kotlinx.serialization.json.jsonPrimitive
import org.drivers.project.R

@Serializable
data class OnlineUsersResponse(val OnlineUserCount: Int)

fun updateUserOnlineStatus(
    context: Context,
    userId: String?,
    isOnline: Boolean,
    coroutineScope: CoroutineScope
) {
    if (userId == null) {
        Log.e("OnlineUsersManager", "Cannot update online status: userId is null")
        return
    }
    
    val apiUrl = "${context.getString(R.string.api_base_url_dev)}/api/users/${userId}/online?code=${context.getString(R.string.api_base_key_dev)}"
    
    coroutineScope.launch {
        try {
            val client = HttpClient(CIO)
            val response = client.put(apiUrl) {
                contentType(ContentType.Application.Json)
                setBody("""{"IsOnline": $isOnline}""")
            }
            
            if (response.status.isSuccess()) {
                Log.d("OnlineUsersManager", "Online status updated successfully: $isOnline")
            } else {
                Log.e("OnlineUsersManager", "Failed to update online status: ${response.status}")
            }
            
            client.close()
        } catch (e: Exception) {
            Log.e("OnlineUsersManager", "Error updating online status: ${e.message}", e)
        }
    }
}


suspend fun fetchOnlineUserCount(context: Context, onlineUserCount: MutableState<Int>) {
    try {
        val apiUrl = "${context.getString(R.string.api_base_url_dev)}/api/users/online/count?code=${context.getString(R.string.api_base_key_dev)}"
        val client = HttpClient(CIO)
        
        val response = client.get(apiUrl)
        
        if (response.status.isSuccess()) {
            val jsonResponse = response.bodyAsText()
            Log.d("OnlineUsersManager", "Online users response: $jsonResponse")
            
            try {
                // Parse the JSON response
                val json = Json { ignoreUnknownKeys = true }
                val parsedResponse = json.decodeFromString<OnlineUsersResponse>(jsonResponse)
                
                onlineUserCount.value = parsedResponse.OnlineUserCount
                Log.d("OnlineUsersManager", "Online users count: ${onlineUserCount.value}")
            } catch (e: Exception) {
                // Fallback to manual parsing if structured parsing fails
                try {
                    val jsonElement = Json.parseToJsonElement(jsonResponse)
                    val count = jsonElement.jsonObject["OnlineUserCount"]?.jsonPrimitive?.content?.toIntOrNull() ?: 0
                    onlineUserCount.value = count
                    Log.d("OnlineUsersManager", "Online users count (manual parse): $count")
                } catch (e2: Exception) {
                    Log.e("OnlineUsersManager", "Failed to parse online users JSON: ${e2.message}", e2)
                }
            }
        } else {
            Log.e("OnlineUsersManager", "Failed to fetch online users count: ${response.status}")
        }
        
        client.close()
    } catch (e: Exception) {
        Log.e("OnlineUsersManager", "Error fetching online users count: ${e.message}", e)
    }
}
