package org.drivers.project.screens

import android.widget.Toast
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.text.BasicTextField
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.TextFieldValue
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import io.ktor.client.*
import io.ktor.client.call.*
import io.ktor.client.plugins.contentnegotiation.ContentNegotiation
import io.ktor.client.request.*
import io.ktor.http.isSuccess
import io.ktor.serialization.kotlinx.json.*
import kotlinx.coroutines.launch
import kotlinx.serialization.Serializable
import kotlinx.serialization.json.Json
import org.drivers.project.R

@Serializable
data class LeaderboardEntry(val username: String, val value: String)

@Serializable
data class FriendRequestDto(val id: Int, val requesterTag: String)

@Serializable
data class FriendDto(val friendTag: String, val friendName: String)

@Serializable
data class DriverStatistics(
    val user: FriendDto,
    val totalTrips: Int,
    val totalDistanceKm: Double,
    val averageDistancePerTripKm: Double,
    val totalDrivingHours: Double,
    val averageSpeedKmH: Double,
    val topSpeedKmH: Double,
    val firstTripDate: String?,
    val lastTripDate: String?,
    val totalAchievements: Int
)

@Serializable
data class UserDto(val U_Id: String, val Name: String)

@Composable
fun LeaderboardScreen(userId: String?) {
    val coroutineScope = rememberCoroutineScope()
    val context = LocalContext.current
    val client = remember {
        HttpClient {
            install(ContentNegotiation) {
                json(Json { ignoreUnknownKeys = true })
            }
        }
    }

    var userName by remember { mutableStateOf("") }
    val userTag = if (!userId.isNullOrBlank()) "$userName#${userId.take(5)}" else ""

    LaunchedEffect(userId) {
        if (!userId.isNullOrBlank()) {
            try {
                val userResponse = client.get(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                )
                if (userResponse.status.isSuccess()) {
                    val user = userResponse.body<UserDto>()
                    userName = user.Name
                }
            } catch (_: Exception) {
                userName = ""
            }
        }
    }

    val categories = listOf(
        "Trips",
        "Totale Distanz",
        "Durchschnittlich km/h pro Trip",
        "Gefahrene Stunden",
        "Durchschnittliche Distanz pro Trip",
        "Höchstgeschwindigkeit",
        "Erster Trip",
        "Letzter Trip",
        "Achievements erreicht"
    )

    var selectedCategory by remember { mutableStateOf(categories.first()) }
    var leaderboardData by remember { mutableStateOf(emptyList<LeaderboardEntry>()) }
    var searchText by remember { mutableStateOf(TextFieldValue("")) }
    var searchResult by remember { mutableStateOf<String?>(null) }
    var showSearch by remember { mutableStateOf(true) }
    var expanded by remember { mutableStateOf(false) }
    var friendRequests by remember { mutableStateOf(emptyList<FriendRequestDto>()) }
    var currentFriends by remember { mutableStateOf(emptyList<String>()) }
    var loading by remember { mutableStateOf(false) }

    fun loadLeaderboard() {
        loading = true
        coroutineScope.launch {
            try {
                val allStats = client.get(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                ).body<List<DriverStatistics>>()

                leaderboardData = when (selectedCategory) {
                    "Trips" -> allStats.sortedByDescending { it.totalTrips }
                        .map { LeaderboardEntry(it.user.friendName, it.totalTrips.toString()) }

                    "Totale Distanz" -> allStats.sortedByDescending { it.totalDistanceKm }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                "%.1f km".format(it.totalDistanceKm)
                            )
                        }

                    "Durchschnittlich km/h pro Trip" -> allStats.sortedByDescending { it.averageSpeedKmH }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                "%.1f km/h".format(it.averageSpeedKmH)
                            )
                        }

                    "Gefahrene Stunden" -> allStats.sortedByDescending { it.totalDrivingHours }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                "%.1f h".format(it.totalDrivingHours)
                            )
                        }

                    "Durchschnittliche Distanz pro Trip" -> allStats.sortedByDescending { it.averageDistancePerTripKm }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                "%.1f km".format(it.averageDistancePerTripKm)
                            )
                        }

                    "Höchstgeschwindigkeit" -> allStats.sortedByDescending { it.topSpeedKmH }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                "%.1f km/h".format(it.topSpeedKmH)
                            )
                        }

                    "Erster Trip" -> allStats.sortedBy { it.firstTripDate ?: "" }
                        .map { LeaderboardEntry(it.user.friendName, it.firstTripDate ?: "-") }

                    "Letzter Trip" -> allStats.sortedByDescending { it.lastTripDate ?: "" }
                        .map { LeaderboardEntry(it.user.friendName, it.lastTripDate ?: "-") }

                    "Achievements erreicht" -> allStats.sortedByDescending { it.totalAchievements }
                        .map {
                            LeaderboardEntry(
                                it.user.friendName,
                                it.totalAchievements.toString()
                            )
                        }

                    else -> emptyList()
                }
            } catch (_: Exception) {
                leaderboardData = emptyList()
            } finally {
                loading = false
            }
        }
    }

    fun loadFriendData() {
        coroutineScope.launch {
            try {
                val requests = client.get(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                )
                    .body<List<FriendRequestDto>>()
                friendRequests = requests

                val friends = client.get(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                )
                    .body<List<FriendDto>>()
                currentFriends = friends.map { it.friendName }
            } catch (_: Exception) {
            }
        }
    }

    fun sendFriendRequest(receiverTag: String) {
        coroutineScope.launch {
            try {
                val response = client.post(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                ) {
                    setBody(mapOf("RequesterTag" to userTag, "ReceiverTag" to receiverTag))
                }
                if (response.status.isSuccess()) searchResult = "Anfrage gesendet"
                else searchResult = "Fehler: ${response.status}"
                loadFriendData()
            } catch (_: Exception) {
                searchResult = "Fehler beim Senden"
            }
        }
    }

    fun respondToRequest(id: Int, accept: Boolean) {
        coroutineScope.launch {
            try {
                val endpoint = if (accept) "accept" else "deny"
                client.post(
                    "base-url" + context.getString(
                        R.string.api_base_key_dev
                    )
                )
                loadFriendData()
            } catch (_: Exception) {
            }
        }
    }

    LaunchedEffect(showSearch) {
        if (showSearch) loadFriendData() else loadLeaderboard()
    }

    Column(modifier = Modifier.fillMaxSize().padding(16.dp)) {
        Row(modifier = Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceEvenly) {
            Button(
                onClick = { showSearch = true },
                colors = ButtonDefaults.buttonColors(
                    containerColor = if (showSearch) MaterialTheme.colorScheme.primary else Color.LightGray,
                    contentColor = if (showSearch) Color.White else Color.Black
                )
            ) { Text("Freunde suchen") }

            Button(
                onClick = { showSearch = false },
                colors = ButtonDefaults.buttonColors(
                    containerColor = if (!showSearch) MaterialTheme.colorScheme.primary else Color.LightGray,
                    contentColor = if (!showSearch) Color.White else Color.Black
                )
            ) { Text("Leaderboard") }
        }

        Column(modifier = Modifier.fillMaxSize().padding(16.dp)) {
            Spacer(modifier = Modifier.height(16.dp))

            if (showSearch) {
                Column(modifier = Modifier.verticalScroll(rememberScrollState())) {
                    Text("Suche nach Freunden", fontWeight = FontWeight.Bold, fontSize = 20.sp)
                    Spacer(modifier = Modifier.height(8.dp))
                    BasicTextField(
                        value = searchText,
                        onValueChange = { searchText = it },
                        modifier = Modifier.fillMaxWidth().padding(8.dp).background(Color.LightGray)
                            .padding(12.dp),
                        singleLine = true
                    )
                    Spacer(modifier = Modifier.height(8.dp))
                    Button(
                        onClick = { sendFriendRequest(searchText.text) },
                        modifier = Modifier.fillMaxWidth()
                    ) {
                        Text("Senden")
                    }
                    Spacer(modifier = Modifier.height(8.dp))
                    Button(
                        onClick = { loadFriendData() },
                        modifier = Modifier.fillMaxWidth()
                    ) {
                        Text("Refresh")
                    }
                    searchResult?.let {
                        Spacer(modifier = Modifier.height(8.dp))
                        Text(
                            it,
                            color = if (it == "Anfrage gesendet") Color(0xFF4CAF50) else Color(
                                0xFFF44336
                            )
                        )
                    }

                    Spacer(modifier = Modifier.height(16.dp))
                    Text("Freundschaftsanfragen", fontWeight = FontWeight.Bold, fontSize = 18.sp)
                    if (friendRequests.isEmpty()) {
                        Text("Keine neuen Freundschaftsanfragen")
                    } else {
                        friendRequests.forEach { req ->
                            Row(
                                modifier = Modifier.fillMaxWidth().padding(vertical = 4.dp),
                                horizontalArrangement = Arrangement.SpaceBetween,
                                verticalAlignment = Alignment.CenterVertically
                            ) {
                                Text(req.requesterTag, modifier = Modifier.weight(1f))
                                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                                    Button(
                                        onClick = { respondToRequest(req.id, true) },
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = Color(0xFFAED581)
                                        )
                                    ) { Text("Annehmen") }
                                    Button(
                                        onClick = { respondToRequest(req.id, false) },
                                        colors = ButtonDefaults.buttonColors(
                                            containerColor = Color(0xFFE57373)
                                        )
                                    ) { Text("Ablehnen") }
                                }
                            }
                        }
                    }

                    Spacer(modifier = Modifier.height(16.dp))
                    Text("Freunde", fontWeight = FontWeight.Bold, fontSize = 18.sp)
                    currentFriends.forEach { friend -> Text(friend) }
                }
            } else {
                Column(modifier = Modifier.fillMaxSize()) {
                    Row(verticalAlignment = Alignment.CenterVertically) {
                        Box {
                            Button(onClick = {
                                expanded = true
                            }) { Text("Filter: $selectedCategory") }
                            DropdownMenu(
                                expanded = expanded,
                                onDismissRequest = { expanded = false }) {
                                categories.forEach { category ->
                                    DropdownMenuItem(onClick = {
                                        selectedCategory = category
                                        expanded = false
                                        loadLeaderboard()
                                    }, text = { Text(category) })
                                }
                            }
                        }
                    }

                    Spacer(modifier = Modifier.height(8.dp))
                    Text("Leaderboard", fontWeight = FontWeight.Bold, fontSize = 20.sp)
                    Spacer(modifier = Modifier.height(8.dp))

                    Column(modifier = Modifier.verticalScroll(rememberScrollState())) {
                        leaderboardData.forEachIndexed { index, entry ->
                            val bgColor = when (index) {
                                0 -> Color(0xFFFFD700)
                                1 -> Color(0xFFC0C0C0)
                                2 -> Color(0xFFCD7F32)
                                else -> Color.Transparent
                            }
                            val textColor =
                                if (index < 3) Color.Black else LocalContentColor.current
                            Row(
                                modifier = Modifier.fillMaxWidth().background(bgColor)
                                    .padding(vertical = 8.dp, horizontal = 12.dp),
                                horizontalArrangement = Arrangement.SpaceBetween,
                                verticalAlignment = Alignment.CenterVertically
                            ) {
                                Text(
                                    "${index + 1}",
                                    color = textColor,
                                    modifier = Modifier.weight(1f)
                                )
                                Text(
                                    entry.username,
                                    color = textColor,
                                    modifier = Modifier.weight(3f)
                                )
                                Text(
                                    entry.value,
                                    color = textColor,
                                    modifier = Modifier.weight(2f),
                                    textAlign = TextAlign.End
                                )
                            }
                        }
                    }
                }
            }
        }
    }
}
