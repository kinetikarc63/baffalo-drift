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
import com.niwpuku6.quzkit.core.theme.WarningClay

@Composable
fun ResetProgressDialog(
    onConfirm: () -> Unit,
    onDismiss: () -> Unit
) {
    AlertDialog(
        onDismissRequest = onDismiss,
        shape = RoundedCornerShape(20.dp),
        containerColor = SandSurface,
        title = {
            Text(
                text = stringResource(R.string.dialog_reset_title),
                style = MaterialTheme.typography.headlineMedium,
                color = InkPrimary
            )
        },
        text = {
            Text(
                text = stringResource(R.string.dialog_reset_body),
                style = MaterialTheme.typography.bodyLarge,
                color = InkSecondary
            )
        },
        confirmButton = {
            TextButton(onClick = onConfirm) {
                Text(
                    text = stringResource(R.string.cta_reset),
                    style = MaterialTheme.typography.titleMedium,
                    color = WarningClay
                )
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) {
                Text(
                    text = stringResource(R.string.cta_keep),
                    style = MaterialTheme.typography.titleMedium,
                    color = InkSecondary
                )
            }
        }
    )
}
