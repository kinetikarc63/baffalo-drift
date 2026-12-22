package com.niwpuku6.quzkit.core.ui

import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.size
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.theme.InkSecondary

@Composable
fun HerdRow(
    count: Int,
    modifier: Modifier = Modifier,
    tokenSize: Int = 26,
    maxTokens: Int = 4
) {
    if (count <= 0) return
    val shown = minOf(count, maxTokens)
    Row(
        verticalAlignment = Alignment.CenterVertically,
        horizontalArrangement = Arrangement.spacedBy(2.dp),
        modifier = modifier.height((tokenSize + 6).dp)
    ) {
        repeat(shown) { index ->
            Image(
                painter = painterResource(R.drawable.sprite_1),
                contentDescription = if (index == 0) stringResource(R.string.cd_bison) else null,
                contentScale = ContentScale.Fit,
                modifier = Modifier.size(tokenSize.dp)
            )
        }
        if (count > shown) {
            Text(
                text = stringResource(R.string.value_overflow, count - shown),
                style = MaterialTheme.typography.labelSmall,
                color = InkSecondary
            )
        }
    }
}
