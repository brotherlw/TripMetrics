package org.drivers.project.screens.ui_elements

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun Speedometer(currentSpeed: Int) {
    val maxSpeed = 250
    val segmentCount = 5
    val segmentSize = maxSpeed / segmentCount
    val primaryColor = MaterialTheme.colorScheme.primary

    val segmentColors = listOf(
        primaryColor,
        Color(0xFF90EE90),
        Color.Yellow,
        Color(0xFFFFA500),
        Color.Red,
    )

    Box(
        contentAlignment = Alignment.Center,
        modifier = Modifier
            .height(320.dp)
            .fillMaxWidth()
    ) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            val strokeWidth = 20f
            val highlightStroke = 36f
            val radius = size.minDimension / 2.1f
            val center = center
            val sweepAngle = 180f / segmentCount

            val fullSegments = currentSpeed / segmentSize
            val remainder = (currentSpeed % segmentSize).toFloat() / segmentSize

            for (i in 0 until segmentCount) {
                val startAngle = 180f + i * sweepAngle

                val highlightFraction = when {
                    i < fullSegments -> 1f
                    i == fullSegments -> remainder
                    else -> 0f
                }
                if (highlightFraction > 0f) {
                    drawArc(
                        color = segmentColors[i].copy(alpha = 0.85f),
                        startAngle = startAngle,
                        sweepAngle = sweepAngle * highlightFraction,
                        useCenter = false,
                        topLeft = Offset(center.x - radius, center.y - radius),
                        size = androidx.compose.ui.geometry.Size(radius * 2, radius * 2),
                        style = Stroke(width = highlightStroke, cap = StrokeCap.Round)
                    )
                }

                drawArc(
                    color = segmentColors[i].copy(alpha = 0.35f),
                    startAngle = startAngle,
                    sweepAngle = sweepAngle,
                    useCenter = false,
                    topLeft = Offset(center.x - radius, center.y - radius),
                    size = androidx.compose.ui.geometry.Size(radius * 2, radius * 2),
                    style = Stroke(width = strokeWidth, cap = StrokeCap.Round)
                )
            }
        }

        Column(horizontalAlignment = Alignment.CenterHorizontally) {
            Text(text = "$currentSpeed", fontSize = 60.sp, fontWeight = FontWeight.Bold)
            Text(text = "km/h", fontSize = 30.sp)
        }
    }
}
