package com.niwpuku6.quzkit.presentation.dialog

import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.Terracotta

@Composable
fun PauseDialog(
    onResume: () -> Unit,
    onRestart: () -> Unit
) {
    AlertDialog(
        onDismissRequest = onResume,
        shape = RoundedCornerShape(20.dp),
        containerColor = SandSurface,
        title = {
            Text(
                text = stringResource(R.string.dialog_pause_title),
                style = MaterialTheme.typography.headlineMedium,
                color = InkPrimary
            )
        },
        text = {
            Text(
                text = stringResource(R.string.dialog_pause_body),
                style = MaterialTheme.typography.bodyLarge,
                color = InkSecondary
            )
        },
        confirmButton = {
            TextButton(onClick = onResume) {
                Text(
                    text = stringResource(R.string.cta_resume),
                    style = MaterialTheme.typography.titleMedium,
                    color = Terracotta
                )
            }
        },
        dismissButton = {
            TextButton(onClick = onRestart) {
                Text(
                    text = stringResource(R.string.cta_restart),
                    style = MaterialTheme.typography.titleMedium,
                    color = InkSecondary
                )
            }
        }
    )
}
