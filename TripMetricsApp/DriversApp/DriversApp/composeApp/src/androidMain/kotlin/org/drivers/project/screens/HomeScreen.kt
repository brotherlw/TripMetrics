package org.drivers.project.screens

import android.location.Location
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.lerp
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.compose.ui.platform.LocalContext
import kotlinx.coroutines.launch
import org.drivers.project.data.location.DefaultLocationClient
import org.drivers.project.data.location.hasLocationPermission
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import android.Manifest
import android.util.Log
import android.widget.Toast
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import java.util.TimeZone
import org.drivers.project.R
import io.ktor.client.*
import io.ktor.client.request.*
import io.ktor.http.*
import io.ktor.client.engine.cio.*
import kotlinx.coroutines.delay
import org.drivers.project.screens.ui_elements.Speedometer
import kotlin.math.max
import org.drivers.project.data.online.fetchOnlineUserCount
import org.drivers.project.data.online.updateUserOnlineStatus

@Composable
fun HomeScreen(
    modifier: Modifier = Modifier,
    userId: String?
) {
    val context = LocalContext.current
    val coroutineScope = rememberCoroutineScope()

    val isTracking = remember { mutableStateOf(false) }
    val locations = remember { mutableStateOf(listOf<Pair<Location, Long>>()) }
    val trackingJob = remember { mutableStateOf<kotlinx.coroutines.Job?>(null) }
    val onlineUserCount = remember { mutableStateOf(0) }

    val distanceKm = calculateDistanceKm(locations.value.map { it.first })
    val currentSpeedKmh = locations.value.lastOrNull()?.first?.speed?.let { it * 3.6 } ?: 0.0

    // Fetch online user count when component loads and every 30 seconds
    LaunchedEffect(Unit) {
        fetchOnlineUserCount(context, onlineUserCount)
        
        while (true) {
            delay(30000) // Update every 30 seconds
            fetchOnlineUserCount(context, onlineUserCount)
        }
    }

    val permissionLauncher = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.RequestMultiplePermissions()
    ) { permissions ->
        val granted = permissions.values.all { it }
        if (granted) {
            Toast.makeText(context, "Location permission granted (callback)", Toast.LENGTH_SHORT).show()
            isTracking.value = true
            locations.value = listOf()
            val client = DefaultLocationClient(
                context.applicationContext,
                com.google.android.gms.location.LocationServices.getFusedLocationProviderClient(context.applicationContext)
            )
            trackingJob.value = coroutineScope.launch {
                client.getLocationUpdates(200L).collect { location ->
                    locations.value = locations.value + (location to System.currentTimeMillis())
                }
            }
            updateUserOnlineStatus(context, userId, true, coroutineScope)
        } else {
            Toast.makeText(context, "Location permission denied", Toast.LENGTH_SHORT).show()
        }
    }

    Column(
        modifier = modifier
            .fillMaxSize()
            .padding(16.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.SpaceAround
    ) {
        Row(
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.Center,
        ) {
            Box(
                modifier = Modifier
                    .size(60.dp)
                    .shadow(4.dp, CircleShape)
                    .background(MaterialTheme.colorScheme.primary, CircleShape)
                    .clickable { /* TODO */ },
                contentAlignment = Alignment.Center
            ) {
                Icon(
                    painter = painterResource(id = android.R.drawable.ic_btn_speak_now),
                    contentDescription = "Mic",
                    tint = MaterialTheme.colorScheme.onPrimary,
                    modifier = Modifier.size(30.dp)
                )
            }

            Spacer(modifier = Modifier.weight(1f))


            Text(text = "Online:", fontWeight = FontWeight.Bold)
            Spacer(modifier = Modifier.width(4.dp))
            Box(
                modifier = Modifier
                    .size(10.dp)
                    .background(Color.Green, CircleShape)
            )
            Spacer(modifier = Modifier.width(4.dp))
            Text(text = "${onlineUserCount.value}")
        }
        
        Speedometer(currentSpeed = currentSpeedKmh.toInt())

        Spacer(modifier = Modifier.height(4.dp))

        Text(text = "Distanz: %.2f km".format(distanceKm), fontSize = 30.sp)

        Button(
            onClick = {
                if (!isTracking.value) {
                    if (context.hasLocationPermission()) {
                        Toast.makeText(context, "Location permission granted", Toast.LENGTH_SHORT).show()
                        isTracking.value = true
                        locations.value = listOf()
                        val client = DefaultLocationClient(
                            context.applicationContext,
                            com.google.android.gms.location.LocationServices.getFusedLocationProviderClient(context.applicationContext)
                        )
                        trackingJob.value = coroutineScope.launch {
                            client.getLocationUpdates(200L).collect { location ->
                                locations.value = locations.value + (location to System.currentTimeMillis())
                            }
                        }
                        // Update online status when tracking starts
                        updateUserOnlineStatus(context, userId, true, coroutineScope)
                    } else {
                        permissionLauncher.launch(
                            arrayOf(
                                Manifest.permission.ACCESS_FINE_LOCATION,
                                Manifest.permission.ACCESS_COARSE_LOCATION
                            )
                        )
                        Toast.makeText(context, "Requesting location permission", Toast.LENGTH_SHORT).show()
                    }
                } else {
                    isTracking.value = false
                    trackingJob.value?.cancel()
                    trackingJob.value = null
                    updateUserOnlineStatus(context, userId, false, coroutineScope)
                    coroutineScope.launch {
                        try {
                            val apiUrl = "${context.getString(R.string.api_base_url_dev)}/api/driverlogbooks?code=${context.getString(R.string.api_base_key_dev)}"

                            if (locations.value.isNotEmpty()) {
                                val result = sendTripDataToApi(apiUrl, locations.value, userId ?: "defaultUserId")
                                Toast.makeText(context, "API call result: $result", Toast.LENGTH_SHORT).show()
                            } else {
                                Toast.makeText(context, "No locations to send", Toast.LENGTH_SHORT).show()
                            }
                        } catch (e: Exception) {
                            Log.e("HomeScreen", "Error sending data: ${e.message}", e)
                            Toast.makeText(context, "Fehler beim Senden: ${e.localizedMessage}", Toast.LENGTH_LONG).show()
                        }
                    }
                }
            },
            colors = ButtonDefaults.buttonColors(
                containerColor = if (isTracking.value)
                    lerp(MaterialTheme.colorScheme.primary, Color.Red, 0.3f)
                else
                    MaterialTheme.colorScheme.primary
            ),
            modifier = Modifier
                .padding(top = 12.dp)
                .height(70.dp)
                .fillMaxWidth()
        ) {
            Text(
                text = if (isTracking.value) "Stop" else "Start Ride",
                color = MaterialTheme.colorScheme.onPrimary,
                fontSize = 30.sp
            )
        }
    }
}

suspend fun sendTripDataToApi(apiUrl: String, locations: List<Pair<Location, Long>>, userId: String): String {
    if (locations.isEmpty()) {
        Log.e("HomeScreen", "No locations to send to API")
        return "No data to send"
    }

    val startTime = locations.first().second
    val endTime = locations.last().second

    val dateFormat = SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'", Locale.US).apply {
        timeZone = TimeZone.getTimeZone("UTC")
    }
    val startTimeFormatted = dateFormat.format(Date(startTime))
    val endTimeFormatted = dateFormat.format(Date(endTime))

    val distanceKm = calculateDistanceKm(locations.map { it.first })

    val topSpeedKmH = calculateTopSpeedKmH(locations.map { it.first })

    // Convert locations to GPS positions list for manual JSON construction
    val gpsPositionsJson = locations.joinToString(", ") { (loc, ts) ->
        val timeFormatted = dateFormat.format(Date(ts))
        """{ "Date_Time": "$timeFormatted", "GPS_Coordinates": "${loc.latitude},${loc.longitude}" }"""
    }

    val jsonString = """
    {
      "U_Id": "$userId", 
      "Start_Date_Time": "$startTimeFormatted", 
      "End_Date_Time": "$endTimeFormatted", 
      "DistanceKm": $distanceKm, 
      "TopSpeedKmH": $topSpeedKmH,
      "GPSPositions": [ $gpsPositionsJson ]
    }
    """.trimIndent()

    Log.d("HomeScreen", "Sending JSON: $jsonString")

    val client = HttpClient(CIO)
    try {
        // Send POST request with the manually created JSON string
        val response = client.post(apiUrl) {
            contentType(ContentType.Application.Json)
            setBody(jsonString)
        }
        
        Log.d("HomeScreen", "API response: ${response.status}")
        return "Status: ${response.status}"
    } catch (e: Exception) {
        Log.e("HomeScreen", "API call failed: ${e.message}", e)
        throw e
    } finally {
        client.close()
    }
}

fun calculateTopSpeedKmH(locations: List<Location>): Double {
    if (locations.isEmpty()) return 0.0

    var topSpeed = 0.0f
    for (location in locations) {
        if (location.hasSpeed()) {
            topSpeed = max(topSpeed, location.speed)
        }
    }
    // Convert m/s to km/h
    return topSpeed * 3.6
}


fun calculateDistanceKm(locations: List<Location>): Double {
    if (locations.size < 2) return 0.0
    var distance = 0f
    for (i in 1 until locations.size) {
        distance += locations[i - 1].distanceTo(locations[i])
    }
    return distance / 1000.0 // Meter zu Kilometer
}
