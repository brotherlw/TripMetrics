package org.drivers.project.screens

import android.Manifest
import android.util.Log
import android.widget.Toast
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.layout.*
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import com.google.android.gms.location.LocationServices
import com.google.android.gms.maps.model.LatLng
import com.google.android.gms.maps.model.CameraPosition
import com.google.maps.android.compose.*
import org.drivers.project.data.location.DefaultLocationClient
import org.drivers.project.data.location.hasLocationPermission
import org.json.JSONException
import org.json.JSONArray
import com.google.maps.android.heatmaps.HeatmapTileProvider
import org.drivers.project.R
import io.ktor.client.*
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.client.plugins.contentnegotiation.*
import io.ktor.serialization.kotlinx.json.*
import kotlinx.serialization.json.Json

fun parseApiResponseToLatLngList(jsonString: String): List<LatLng> {
    try {
        val jsonArray = JSONArray(jsonString)
        val result = mutableListOf<LatLng>()
        
        for (i in 0 until jsonArray.length()) {
            val item = jsonArray.getString(i)
            val coordinates = item.split(",")
            if (coordinates.size >= 2) {
                try {
                    val lat = coordinates[0].toDouble()
                    val lng = coordinates[1].toDouble()
                    result.add(LatLng(lat, lng))
                } catch (e: NumberFormatException) {
                    Log.e("MapScreen", "Error parsing coordinates: $item", e)
                }
            }
        }
        return result
    } catch (e: JSONException) {
        Log.e("MapScreen", "Error parsing JSON: $jsonString", e)
        return emptyList()
    }
}

@Composable
fun MapScreen(
    userId: String?
) {
    var isMapLoaded by remember { mutableStateOf(false) }
    var mapError by remember { mutableStateOf<String?>(null) }
    val context = LocalContext.current
    var hasLocationPermission by remember { mutableStateOf(context.hasLocationPermission()) }
    
    val cameraPositionState = rememberCameraPositionState {
        /* TODO Kamera Position ändern */
        position = CameraPosition.fromLatLngZoom(LatLng(base, location), 10f) 
    }
    
    // Permission launcher
    val permissionLauncher = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.RequestMultiplePermissions()
    ) { permissions ->
        hasLocationPermission = permissions.values.all { it }
    }
    
    // Request location permissions on first launch
    LaunchedEffect(Unit) {
        if (!hasLocationPermission) {
            permissionLauncher.launch(
                arrayOf(
                    Manifest.permission.ACCESS_FINE_LOCATION,
                    Manifest.permission.ACCESS_COARSE_LOCATION
                )
            )
        }
    }
    
    // Collect location updates when permission is granted
    LaunchedEffect(hasLocationPermission) {
        if (hasLocationPermission) {
            val locationClient = DefaultLocationClient(
                context,
                LocationServices.getFusedLocationProviderClient(context)
            )
            try {
                locationClient.getLocationUpdates(5000L).collect {}  // Just to keep location active
            } catch (e: Exception) {
                mapError = e.message
            }
        }
    }
    
    var heatmapProvider by remember { mutableStateOf<HeatmapTileProvider?>(null) }
    
    LaunchedEffect(Unit) {
        try {
            val client = HttpClient {
                install(ContentNegotiation) {
                    json(Json {
                        ignoreUnknownKeys = true
                        isLenient = true
                    })
                }
            }
            
            val apiUrl = "${context.getString(R.string.api_base_url_dev)}/api/gpspositions/user/${userId}?code=${context.getString(R.string.api_base_key_dev)}"
            
            val response: HttpResponse = client.get(apiUrl)
            val responseBody = response.bodyAsText()
            
            val latLngs = parseApiResponseToLatLngList(responseBody)
            
            if (latLngs.isNotEmpty()) {
                heatmapProvider = HeatmapTileProvider.Builder()
                    .data(latLngs)
                    .radius(25) // TODO Optional: Customize radius
                    .build()
            } else {
                mapError = "No heatmap data available"
            }
            
            client.close()
        } catch (e: Exception) {
            Log.e("MapScreen", "Error loading heatmap data: ${e.message}", e)
            mapError = "Problem loading heatmap data: ${e.message}"
        }
    }
    
    GoogleMap(
        modifier = Modifier.fillMaxSize(),
        cameraPositionState = cameraPositionState,
        onMapLoaded = { isMapLoaded = true },
        properties = MapProperties(isMyLocationEnabled = hasLocationPermission),
        uiSettings = MapUiSettings(
            myLocationButtonEnabled = hasLocationPermission,
            zoomControlsEnabled = true
        )
    ) {
        // Add heatmap as a tile overlay
        heatmapProvider?.let { provider ->
            TileOverlay(
                tileProvider = provider,
                transparency = 0.5f, // adjust transparency
                visible = true
            )
        }
    }

    mapError?.let {
        Toast.makeText(context, it, Toast.LENGTH_SHORT).show()
        mapError = null
    }
}
