package com.niwpuku6.quzkit.core.ui

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.size
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.graphics.drawscope.DrawScope
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.unit.Dp
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.Terracotta
import kotlin.math.PI
import kotlin.math.cos
import kotlin.math.sin

@Composable
fun StarRow(
    earned: Int,
    total: Int,
    modifier: Modifier = Modifier,
    starSize: Dp = 34.dp,
    filled: Color = Terracotta,
    empty: Color = SandBorder
) {
    Row(
        verticalAlignment = Alignment.CenterVertically,
        horizontalArrangement = Arrangement.spacedBy(8.dp),
        modifier = modifier
    ) {
        repeat(total) { index ->
            Canvas(modifier = Modifier.size(starSize)) {
                drawStar(
                    tint = if (index < earned) filled else empty,
                    solid = index < earned
                )
            }
        }
    }
}

private fun DrawScope.drawStar(tint: Color, solid: Boolean) {
    val radius = size.minDimension / 2f
    val inner = radius * 0.46f
    val centerX = size.width / 2f
    val centerY = size.height / 2f
    val path = Path()
    for (step in 0 until 10) {
        val currentRadius = if (step % 2 == 0) radius * 0.94f else inner
        val angle = (-PI / 2.0) + step * (PI / 5.0)
        val x = centerX + (currentRadius * cos(angle)).toFloat()
        val y = centerY + (currentRadius * sin(angle)).toFloat()
        if (step == 0) path.moveTo(x, y) else path.lineTo(x, y)
    }
    path.close()
    if (solid) {
        drawPath(path = path, color = tint)
    } else {
        drawPath(path = path, color = tint, style = Stroke(width = 2.5f))
    }
    if (solid) {
        drawCircle(
            color = Color.White.copy(alpha = 0.25f),
            radius = radius * 0.16f,
            center = Offset(centerX - radius * 0.18f, centerY - radius * 0.22f)
        )
    }
}
