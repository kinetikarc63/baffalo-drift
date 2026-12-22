package com.niwpuku6.quzkit.presentation.settings

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Switch
import androidx.compose.material3.SwitchDefaults
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.semantics.stateDescription
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.theme.InkOnDark
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.SandSurfaceAlt
import com.niwpuku6.quzkit.core.theme.WarningClay
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.ScreenHeader
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton
import com.niwpuku6.quzkit.presentation.dialog.ResetProgressDialog

@Composable
fun SettingsPanel(
    factory: AppViewModelFactory,
    onMenu: () -> Unit,
    modifier: Modifier = Modifier
) {
    val settingsViewModel: SettingsViewModel = viewModel(factory = factory)
    val state by settingsViewModel.state.collectAsStateWithLifecycle()
    var confirming by remember { mutableStateOf(false) }
    LaunchedEffect(Unit) {
        settingsViewModel.refresh()
    }
    PrairieBackdrop(
        overlay = listOf(
            Color(0x66FAF5EC),
            Color(0xE6F2EAD8),
            Color(0xF5E8DDC4)
        ),
        modifier = modifier
    ) {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
        ) {
            ScreenHeader(
                title = stringResource(R.string.label_settings),
                subtitle = null,
                onHome = onMenu
            )
            Column(
                modifier = Modifier
                    .weight(1f)
                    .fillMaxWidth()
                    .padding(horizontal = 20.dp, vertical = 16.dp)
            ) {
                ToggleRow(
                    title = stringResource(R.string.setting_forecast_numbers),
                    note = stringResource(R.string.setting_forecast_note),
                    checked = state.forecastNumbers,
                    onChange = { settingsViewModel.setForecastNumbers(it) }
                )
                Spacer(modifier = Modifier.height(12.dp))
                ToggleRow(
                    title = stringResource(R.string.setting_depth_bands),
                    note = stringResource(R.string.setting_depth_note),
                    checked = state.depthBands,
                    onChange = { settingsViewModel.setDepthBands(it) }
                )
                Spacer(modifier = Modifier.height(12.dp))
                Surface(
                    shape = RoundedCornerShape(16.dp),
                    color = SandSurface.copy(alpha = 0.95f),
                    border = BorderStroke(1.dp, WarningClay.copy(alpha = 0.6f)),
                    shadowElevation = 4.dp,
                    modifier = Modifier.fillMaxWidth()
                ) {
                    Column(
                        modifier = Modifier
                            .fillMaxWidth()
                            .padding(horizontal = 16.dp, vertical = 10.dp)
                    ) {
                        TextButton(
                            onClick = { confirming = true },
                            modifier = Modifier
                                .fillMaxWidth()
                                .height(48.dp)
                        ) {
                            Text(
                                text = stringResource(R.string.setting_reset),
                                style = MaterialTheme.typography.titleMedium,
                                color = WarningClay
                            )
                        }
                        Text(
                            text = stringResource(R.string.setting_reset_note),
                            style = MaterialTheme.typography.bodyMedium,
                            color = InkSecondary
                        )
                    }
                }
            }
            TrailOutlineButton(
                text = stringResource(R.string.cta_menu),
                onClick = onMenu,
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(horizontal = 24.dp)
            )
            Spacer(modifier = Modifier.height(22.dp))
        }
    }
    if (confirming) {
        ResetProgressDialog(
            onConfirm = {
                confirming = false
                settingsViewModel.resetProgress()
            },
            onDismiss = { confirming = false }
        )
    }
}

@Composable
private fun ToggleRow(
    title: String,
    note: String,
    checked: Boolean,
    onChange: (Boolean) -> Unit
) {
    val stateLabel = if (checked) {
        stringResource(R.string.state_option_on)
    } else {
        stringResource(R.string.state_option_off)
    }
    Surface(
        shape = RoundedCornerShape(16.dp),
        color = SandSurface.copy(alpha = 0.95f),
        border = BorderStroke(1.dp, SandBorder),
        shadowElevation = 4.dp,
        modifier = Modifier.fillMaxWidth()
    ) {
        Row(
            verticalAlignment = Alignment.CenterVertically,
            modifier = Modifier
                .fillMaxWidth()
                .heightIn(min = 72.dp)
                .padding(horizontal = 16.dp, vertical = 10.dp)
                .semantics { stateDescription = stateLabel }
        ) {
            Column(modifier = Modifier.weight(1f)) {
                Text(
                    text = title,
                    style = MaterialTheme.typography.titleMedium,
                    color = InkPrimary
                )
                Spacer(modifier = Modifier.height(3.dp))
                Text(
                    text = note,
                    style = MaterialTheme.typography.bodyMedium,
                    color = InkSecondary
                )
            }
            Spacer(modifier = Modifier.width(12.dp))
            Switch(
                checked = checked,
                onCheckedChange = onChange,
                colors = SwitchDefaults.colors(
                    checkedThumbColor = InkOnDark,
                    checkedTrackColor = PondWater,
                    uncheckedThumbColor = InkSecondary,
                    uncheckedTrackColor = SandSurfaceAlt
                )
            )
        }
    }
}
