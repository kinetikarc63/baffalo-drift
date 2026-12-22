package com.niwpuku6.quzkit.core.ui

import androidx.compose.animation.core.Spring
import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.animation.core.spring
import androidx.compose.foundation.background
import androidx.compose.foundation.interaction.MutableInteractionSource
import androidx.compose.foundation.interaction.collectIsPressedAsState
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.graphicsLayer
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.TextStyle
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.Dp
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkOnDark
import com.niwpuku6.quzkit.core.theme.PondDeep
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.SandSurfaceAlt
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.theme.TerracottaDeep

enum class ButtonTone { Clay, Water, Sage }

@Composable
fun PrairieButton(
    text: String,
    onClick: () -> Unit,
    modifier: Modifier = Modifier,
    enabled: Boolean = true,
    tone: ButtonTone = ButtonTone.Clay,
    height: Dp = 60.dp,
    iconRes: Int? = null,
    textStyle: TextStyle = MaterialTheme.typography.titleMedium
) {
    val interaction = remember { MutableInteractionSource() }
    val pressed by interaction.collectIsPressedAsState()
    val scale by animateFloatAsState(
        targetValue = if (pressed && enabled) 0.96f else 1f,
        animationSpec = spring(dampingRatio = 0.55f, stiffness = Spring.StiffnessHigh)
    )
    val shape = RoundedCornerShape(18.dp)
    val start = when (tone) {
        ButtonTone.Clay -> Terracotta
        ButtonTone.Water -> PondWater
        ButtonTone.Sage -> Sage
    }
    val end = when (tone) {
        ButtonTone.Clay -> TerracottaDeep
        ButtonTone.Water -> PondDeep
        ButtonTone.Sage -> PondDeep
    }
    val brush = if (enabled) {
        Brush.horizontalGradient(listOf(start, end))
    } else {
        Brush.horizontalGradient(listOf(SandSurfaceAlt, SandSurfaceAlt))
    }
    Button(
        onClick = onClick,
        enabled = enabled,
        interactionSource = interaction,
        shape = shape,
        contentPadding = PaddingValues(horizontal = 18.dp),
        elevation = ButtonDefaults.buttonElevation(defaultElevation = 0.dp, pressedElevation = 0.dp),
        colors = ButtonDefaults.buttonColors(
            containerColor = androidx.compose.ui.graphics.Color.Transparent,
            contentColor = InkOnDark,
            disabledContainerColor = androidx.compose.ui.graphics.Color.Transparent,
            disabledContentColor = InkMuted
        ),
        modifier = modifier
            .fillMaxWidth()
            .height(height)
            .graphicsLayer {
                scaleX = scale
                scaleY = scale
            }
            .shadow(elevation = if (enabled) 10.dp else 0.dp, shape = shape, clip = false)
            .background(brush, shape)
    ) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            if (iconRes != null) {
                Icon(
                    painter = painterResource(iconRes),
                    contentDescription = null,
                    tint = if (enabled) InkOnDark else InkMuted,
                    modifier = Modifier.size(24.dp)
                )
                Spacer(modifier = Modifier.width(10.dp))
            }
            Text(
                text = text,
                style = textStyle,
                textAlign = TextAlign.Center
            )
        }
    }
}
