package org.drivers.project.screens

import android.widget.Toast
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Divider
import androidx.compose.material3.Text
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontStyle
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import io.ktor.client.plugins.contentnegotiation.ContentNegotiation
import org.drivers.project.R
import io.ktor.serialization.kotlinx.json.*
import io.ktor.client.*
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.http.isSuccess
import kotlinx.serialization.json.Json
import android.util.Log
import org.drivers.project.data.Achievement

@Composable
fun AchievementsScreen(
    modifier: Modifier = Modifier,
    userId: String? = null
) {
    val context = LocalContext.current
    val (isLoading, setIsLoading) = remember { mutableStateOf(true) }
    val (isSuccess, setIsSuccess) = remember { mutableStateOf(false) }
    val (achievements, setAchievements) = remember { mutableStateOf<List<Achievement>>(emptyList()) }
    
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
            val apiUrl =
                "${context.getString(R.string.api_base_url_dev)}/api/userachievements/${userId}?code=${
                    context.getString(R.string.api_base_key_dev)
                }"
            val response: HttpResponse = client.get(apiUrl)
            if (response.status.isSuccess()) {
                val responseBody = response.bodyAsText()
                val parsedAchievements = Json.decodeFromString<List<Achievement>>(responseBody)
                setAchievements(parsedAchievements)
                setIsSuccess(true)
            } else {
                setIsSuccess(false)
                Toast.makeText(context, "Failed to load achievements", Toast.LENGTH_SHORT).show()
            }
        } catch (e: Exception) {
            setIsSuccess(false)
            Toast.makeText(context, "An error occurred: ${e.message}", Toast.LENGTH_SHORT).show()
            Log.e("AchievementsScreen", "Error loading: ${e.message}", e)
        } finally {
            setIsLoading(false)
        }
    }
    
    Column(
        modifier = Modifier.fillMaxSize()
            .verticalScroll(rememberScrollState()),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Top
    ) {
        Text(
            text = "Achievements",
            modifier = Modifier.padding(16.dp),
            fontWeight = FontWeight.Bold,
            fontSize = 22.sp
        )
        
        if (isLoading) {
            Text(
                text = "Loading achievements...",
                modifier = Modifier.padding(16.dp)
            )
        } else if (isSuccess) {
            if (achievements.isEmpty()) {
                Text(
                    text = "No achievements found",
                    modifier = Modifier.padding(16.dp)
                )
            } else {
                Column(modifier = Modifier.fillMaxWidth()) {
                    achievements.forEach { achievement ->
                        AchievementItem(achievement)
                        Divider(modifier = Modifier.padding(horizontal = 16.dp))
                    }
                }
            }
        } else {
            Text(
                text = "There are no achievements yet.",
                modifier = Modifier.padding(16.dp),
                color = Color.Red
            )
        }
    }
}

@Composable
fun AchievementItem(achievement: Achievement) {
    Row(
        modifier = Modifier
            .fillMaxWidth()
            .padding(16.dp),
        verticalAlignment = Alignment.CenterVertically
    ) {
        Box(
            contentAlignment = Alignment.Center,
            modifier = Modifier
                .size(60.dp)
                .padding(4.dp)
        ) {
            Canvas(modifier = Modifier.size(60.dp)) {
                // Background circle
                drawCircle(
                    color = Color.LightGray,
                    radius = size.minDimension / 2,
                    style = Stroke(width = 8f)
                )
                
                val sweepAngle = 360f * achievement.AchievementPercentage / 100f
                drawArc(
                    color = if (achievement.AchievementPercentage.toInt() == 100) Color.Green else Color.Blue,
                    startAngle = -90f,
                    sweepAngle = sweepAngle.toFloat(),
                    useCenter = false,
                    style = Stroke(width = 8f, cap = StrokeCap.Round)
                )
            }
            
            Text(
                text = "${achievement.AchievementPercentage.toInt()}%",
                fontWeight = FontWeight.Bold,
                textAlign = TextAlign.Center
            )
        }
        
        Spacer(modifier = Modifier.width(16.dp))
        
        Column {
            Text(
                text = achievement.AchievementName,
                fontWeight = FontWeight.Bold,
                fontSize = 16.sp
            )
            Spacer(modifier = Modifier.height(4.dp))
            Text(
                text = achievement.AchievementDescription,
                fontSize = 14.sp
            )
            Spacer(modifier = Modifier.height(4.dp))
            Text(
                text = achievement.CategoryDescription,
                fontStyle = FontStyle.Italic,
                color = Color.Gray,
                fontSize = 12.sp
            )
        }
    }
}
