package com.niwpuku6.quzkit.core.ui

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.Dp
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.SandBackground
import com.niwpuku6.quzkit.core.theme.SandBorder

@Composable
fun TrailOutlineButton(
    text: String,
    onClick: () -> Unit,
    modifier: Modifier = Modifier,
    enabled: Boolean = true,
    active: Boolean = false,
    height: Dp = 48.dp
) {
    val border = if (active) PondWater else SandBorder
    val fill = if (active) PondWater.copy(alpha = 0.14f) else SandBackground.copy(alpha = 0.55f)
    OutlinedButton(
        onClick = onClick,
        enabled = enabled,
        shape = RoundedCornerShape(14.dp),
        border = BorderStroke(1.5.dp, if (enabled) border else SandBorder.copy(alpha = 0.45f)),
        contentPadding = PaddingValues(horizontal = 12.dp),
        colors = ButtonDefaults.outlinedButtonColors(
            containerColor = fill,
            contentColor = if (active) PondWater else InkPrimary,
            disabledContainerColor = fill.copy(alpha = 0.3f),
            disabledContentColor = InkMuted
        ),
        modifier = modifier.height(height)
    ) {
        Text(
            text = text,
            style = MaterialTheme.typography.labelSmall,
            textAlign = TextAlign.Center,
            maxLines = 1
        )
    }
}
