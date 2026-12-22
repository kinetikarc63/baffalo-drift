package com.niwpuku6.quzkit.core.ui

import androidx.compose.animation.core.Animatable
import androidx.compose.animation.core.FastOutSlowInEasing
import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.animation.core.tween
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.offset
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clipToBounds
import androidx.compose.ui.geometry.CornerRadius
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.contentDescription
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.semantics.stateDescription
import androidx.compose.ui.unit.IntOffset
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.theme.EarthHollow
import com.niwpuku6.quzkit.core.theme.EarthRim
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.PondDeep
import com.niwpuku6.quzkit.core.theme.PondShine
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.SandBackground
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.WarningClay
import kotlin.math.roundToInt

@Composable
fun WaterBasin(
    name: String,
    depth: Int,
    capacity: Int,
    banded: Boolean,
    strained: Boolean,
    modifier: Modifier = Modifier
) {
    val fraction by animateFloatAsState(
        targetValue = (depth.toFloat() / capacity.toFloat()).coerceIn(0f, 1f),
        animationSpec = tween(durationMillis = 450, easing = FastOutSlowInEasing)
    )
    val shake = remember { Animatable(0f) }
    LaunchedEffect(strained) {
        if (strained) {
            shake.animateTo(1f, tween(110))
            shake.animateTo(-1f, tween(110))
            shake.animateTo(0.6f, tween(100))
            shake.animateTo(0f, tween(100))
        }
    }
    val depthLabel = stringResource(R.string.state_depth, depth, capacity)
    Box(
        modifier = modifier
            .fillMaxWidth()
            .height(92.dp)
            .offset { IntOffset((shake.value * 7f).roundToInt(), 0) }
            .clipToBounds()
            .semantics {
                contentDescription = name
                stateDescription = depthLabel
            }
    ) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            val rimRadius = CornerRadius(16.dp.toPx(), 16.dp.toPx())
            drawRoundRect(color = EarthRim, cornerRadius = rimRadius)
            val inset = 3.dp.toPx()
            val innerSize = Size(size.width - inset * 2f, size.height - inset * 2f)
            drawRoundRect(
                color = EarthHollow,
                topLeft = Offset(inset, inset),
                size = innerSize,
                cornerRadius = CornerRadius(13.dp.toPx(), 13.dp.toPx())
            )
            if (depth <= 0) {
                val step = innerSize.height / 5f
                for (index in 1..4) {
                    val y = inset + step * index
                    drawLine(
                        color = EarthRim.copy(alpha = 0.5f),
                        start = Offset(inset + 10f, y),
                        end = Offset(inset + innerSize.width - 10f, y - 6f),
                        strokeWidth = 1.5.dp.toPx()
                    )
                }
            } else {
                val waterHeight = innerSize.height * fraction
                val top = inset + innerSize.height - waterHeight
                if (banded) {
                    val bandHeight = innerSize.height / capacity.toFloat()
                    for (index in 0 until depth) {
                        val bandTop = inset + innerSize.height - bandHeight * (index + 1)
                        val tint = if (index % 2 == 0) PondWater else PondDeep
                        drawRect(
                            color = tint,
                            topLeft = Offset(inset, bandTop),
                            size = Size(innerSize.width, bandHeight - 1.dp.toPx())
                        )
                    }
                } else {
                    drawRect(
                        brush = Brush.verticalGradient(
                            colors = listOf(PondShine, PondWater, PondDeep),
                            startY = top,
                            endY = inset + innerSize.height
                        ),
                        topLeft = Offset(inset, top),
                        size = Size(innerSize.width, waterHeight)
                    )
                }
                drawLine(
                    color = SandBackground.copy(alpha = 0.55f),
                    start = Offset(inset + 6f, top + 1.dp.toPx()),
                    end = Offset(inset + innerSize.width - 6f, top + 1.dp.toPx()),
                    strokeWidth = 2.dp.toPx()
                )
            }
            drawLine(
                color = SandBorder.copy(alpha = 0.35f),
                start = Offset(inset, inset + 2f),
                end = Offset(inset + innerSize.width, inset + 2f),
                strokeWidth = 2.dp.toPx()
            )
            if (strained) {
                drawRoundRect(
                    color = WarningClay.copy(alpha = 0.55f),
                    cornerRadius = rimRadius,
                    style = androidx.compose.ui.graphics.drawscope.Stroke(width = 2.5.dp.toPx())
                )
            }
        }
        Text(
            text = name,
            style = MaterialTheme.typography.labelSmall,
            color = SandBorder,
            modifier = Modifier
                .align(Alignment.TopStart)
                .padding(start = 12.dp, top = 8.dp)
        )
        if (depth <= 0) {
            Text(
                text = stringResource(R.string.label_dry_basin),
                style = MaterialTheme.typography.titleMedium,
                color = InkMuted,
                modifier = Modifier.align(Alignment.Center)
            )
        }
    }
}
