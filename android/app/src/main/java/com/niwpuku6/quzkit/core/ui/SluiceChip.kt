package com.niwpuku6.quzkit.core.ui

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.Image
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.semantics.stateDescription
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.SandSurfaceAlt

@Composable
fun SluiceChip(
    open: Boolean,
    onToggle: () -> Unit,
    modifier: Modifier = Modifier,
    enabled: Boolean = true
) {
    val accent = if (open) Sage else InkMuted
    val label = if (open) {
        stringResource(R.string.sluice_open)
    } else {
        stringResource(R.string.sluice_shut)
    }
    val state = if (open) {
        stringResource(R.string.state_sluice_open)
    } else {
        stringResource(R.string.state_sluice_shut)
    }
    Surface(
        shape = RoundedCornerShape(12.dp),
        color = if (open) Sage.copy(alpha = 0.18f) else SandSurfaceAlt,
        border = BorderStroke(1.5.dp, accent),
        shadowElevation = 4.dp,
        modifier = modifier
            .width(168.dp)
            .height(48.dp)
            .clickable(enabled = enabled, onClick = onToggle)
            .semantics { stateDescription = state }
    ) {
        Row(
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.Center,
            modifier = Modifier.padding(horizontal = 12.dp)
        ) {
            Image(
                painter = painterResource(R.drawable.sprite_3),
                contentDescription = stringResource(R.string.cd_sluice),
                contentScale = ContentScale.Fit,
                modifier = Modifier.size(28.dp)
            )
            Spacer(modifier = Modifier.width(10.dp))
            Text(
                text = label,
                style = MaterialTheme.typography.labelSmall,
                color = InkPrimary
            )
            Spacer(modifier = Modifier.width(10.dp))
            Canvas(modifier = Modifier.size(18.dp)) {
                val stroke = 2.5.dp.toPx()
                val alpha = if (open) 1f else 0.35f
                drawLine(
                    color = accent.copy(alpha = alpha),
                    start = Offset(size.width * 0.18f, size.height * 0.35f),
                    end = Offset(size.width * 0.5f, size.height * 0.72f),
                    strokeWidth = stroke,
                    cap = StrokeCap.Round
                )
                drawLine(
                    color = accent.copy(alpha = alpha),
                    start = Offset(size.width * 0.82f, size.height * 0.35f),
                    end = Offset(size.width * 0.5f, size.height * 0.72f),
                    strokeWidth = stroke,
                    cap = StrokeCap.Round
                )
            }
        }
    }
}
