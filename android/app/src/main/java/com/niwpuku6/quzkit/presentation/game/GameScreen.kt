package com.niwpuku6.quzkit.presentation.game

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.DisposableEffect
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.alpha
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.PathEffect
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.LiveRegionMode
import androidx.compose.ui.semantics.liveRegion
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.semantics.stateDescription
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkOnDark
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondDeep
import com.niwpuku6.quzkit.core.theme.PondShine
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.SandSurfaceAlt
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.theme.WarningClay
import com.niwpuku6.quzkit.core.ui.ButtonTone
import com.niwpuku6.quzkit.core.ui.HerdRow
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.PrairieButton
import com.niwpuku6.quzkit.core.ui.ReserveGate
import com.niwpuku6.quzkit.core.ui.ScreenHeader
import com.niwpuku6.quzkit.core.ui.SectionLabel
import com.niwpuku6.quzkit.core.ui.SluiceChip
import com.niwpuku6.quzkit.core.ui.StatCard
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton
import com.niwpuku6.quzkit.core.ui.WaterBasin
import com.niwpuku6.quzkit.domain.model.StageResult
import com.niwpuku6.quzkit.presentation.dialog.PauseDialog

@Composable
fun GameScreen(
    factory: AppViewModelFactory,
    stageIndex: Int,
    token: Int,
    onLeave: () -> Unit,
    onFinished: (StageResult) -> Unit,
    modifier: Modifier = Modifier
) {
    val gameViewModel: GameViewModel = viewModel(factory = factory)
    val state by gameViewModel.state.collectAsStateWithLifecycle()
    var paused by remember { mutableStateOf(false) }

    LaunchedEffect(stageIndex, token) {
        gameViewModel.load(stageIndex, token)
    }
    LaunchedEffect(Unit) {
        gameViewModel.events.collect { event ->
            when (event) {
                is GameEvent.Finished -> onFinished(event.result)
            }
        }
    }
    DisposableEffect(Unit) {
        onDispose { gameViewModel.pause() }
    }

    GameContent(
        state = state,
        onLeave = onLeave,
        onPause = { paused = true },
        onPour = { node -> gameViewModel.pour(node) },
        onSluice = { index -> gameViewModel.toggleSluice(index) },
        onForecast = { gameViewModel.toggleForecast() },
        onLure = { gameViewModel.armLure() },
        onAdvance = { gameViewModel.advance() },
        modifier = modifier
    )

    if (paused) {
        PauseDialog(
            onResume = { paused = false },
            onRestart = {
                paused = false
                gameViewModel.restart()
            }
        )
    }
}

@Composable
private fun GameContent(
    state: GameUiState,
    onLeave: () -> Unit,
    onPause: () -> Unit,
    onPour: (Int) -> Unit,
    onSluice: (Int) -> Unit,
    onForecast: () -> Unit,
    onLure: () -> Unit,
    onAdvance: () -> Unit,
    modifier: Modifier = Modifier
) {
    PrairieBackdrop(
        overlay = listOf(
            Color(0xE6FAF5EC),
            Color(0xF2F2EAD8),
            Color(0xFAE8DDC4)
        ),
        modifier = modifier
    ) {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
        ) {
            ScreenHeader(
                title = stringResource(R.string.value_fraction, state.turn, state.turnLimit),
                subtitle = stringResource(R.string.value_stage, state.stageIndex),
                onHome = onLeave,
                onPause = onPause
            )
            Column(
                modifier = Modifier
                    .weight(1f)
                    .fillMaxWidth()
                    .verticalScroll(rememberScrollState())
                    .padding(horizontal = 16.dp, vertical = 10.dp)
            ) {
                SectionLabel(text = state.stageName)
                Spacer(modifier = Modifier.height(8.dp))
                if (state.storm) {
                    StormBanner()
                    Spacer(modifier = Modifier.height(8.dp))
                }
                state.ponds.forEach { pond ->
                    PondRow(
                        pond = pond,
                        depthBands = state.depthBands,
                        forecastOn = state.forecastOn,
                        forecastNumbers = state.forecastNumbers,
                        onPour = { onPour(pond.nodeId) }
                    )
                    val chip = state.sluices.firstOrNull { it.upperNode == pond.nodeId }
                    if (chip != null) {
                        Spacer(modifier = Modifier.height(6.dp))
                        SluiceChip(
                            open = chip.open,
                            onToggle = { onSluice(chip.index) },
                            enabled = state.phase == GamePhase.IDLE,
                            modifier = Modifier.align(Alignment.CenterHorizontally)
                        )
                    }
                    Spacer(modifier = Modifier.height(8.dp))
                }
                ReserveGate(arrived = state.herdSaved, total = state.herdTotal)
                Spacer(modifier = Modifier.height(10.dp))
            }
            StatStrip(state = state)
            ControlsPanel(
                state = state,
                onForecast = onForecast,
                onLure = onLure,
                onAdvance = onAdvance
            )
        }
    }
}

@Composable
private fun StormBanner() {
    Surface(
        shape = RoundedCornerShape(10.dp),
        color = SandSurface,
        border = BorderStroke(1.dp, WarningClay),
        modifier = Modifier.fillMaxWidth()
    ) {
        Text(
            text = stringResource(R.string.storm_banner),
            style = MaterialTheme.typography.labelSmall,
            color = WarningClay,
            textAlign = TextAlign.Center,
            modifier = Modifier
                .fillMaxWidth()
                .padding(vertical = 8.dp)
        )
    }
}

@Composable
private fun PondRow(
    pond: PondView,
    depthBands: Boolean,
    forecastOn: Boolean,
    forecastNumbers: Boolean,
    onPour: () -> Unit
) {
    Row(
        verticalAlignment = Alignment.Top,
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(modifier = Modifier.weight(1f)) {
            WaterBasin(
                name = pond.name,
                depth = pond.depth,
                capacity = 9,
                banded = depthBands,
                strained = pond.strained
            )
            Spacer(modifier = Modifier.height(4.dp))
            HerdRow(count = pond.animals)
            if (pond.lured) {
                SectionLabel(text = stringResource(R.string.cta_lure))
            }
            if (forecastOn && pond.moving) {
                Canvas(
                    modifier = Modifier
                        .fillMaxWidth()
                        .height(14.dp)
                ) {
                    drawLine(
                        color = PondWater.copy(alpha = 0.6f),
                        start = Offset(size.width * 0.18f, 0f),
                        end = Offset(size.width * 0.18f, size.height),
                        strokeWidth = 2.5.dp.toPx(),
                        cap = StrokeCap.Round,
                        pathEffect = PathEffect.dashPathEffect(floatArrayOf(8f, 8f))
                    )
                }
            }
        }
        Spacer(modifier = Modifier.width(10.dp))
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            modifier = Modifier.width(76.dp)
        ) {
            Text(
                text = stringResource(R.string.value_fraction, pond.depth, 9),
                style = MaterialTheme.typography.titleMedium,
                color = PondDeep,
                modifier = Modifier.semantics { liveRegion = LiveRegionMode.Polite }
            )
            if (forecastOn && forecastNumbers && pond.ghostDepth >= 0) {
                Text(
                    text = stringResource(R.string.value_plain, pond.ghostDepth),
                    style = MaterialTheme.typography.labelSmall,
                    color = PondWater.copy(alpha = 0.7f)
                )
            }
            Spacer(modifier = Modifier.height(6.dp))
            PourControl(enabled = pond.pourEnabled, onClick = onPour)
        }
    }
}

@Composable
private fun PourControl(enabled: Boolean, onClick: () -> Unit) {
    Box(
        contentAlignment = Alignment.Center,
        modifier = Modifier
            .size(56.dp)
            .alpha(if (enabled) 1f else 0.4f)
            .background(
                Brush.verticalGradient(listOf(PondShine, PondDeep)),
                CircleShape
            )
    ) {
        IconButton(
            onClick = onClick,
            enabled = enabled,
            modifier = Modifier.size(56.dp)
        ) {
            Column(horizontalAlignment = Alignment.CenterHorizontally) {
                Image(
                    painter = painterResource(R.drawable.sprite_2),
                    contentDescription = stringResource(R.string.cd_pour),
                    contentScale = ContentScale.Fit,
                    modifier = Modifier.size(22.dp)
                )
                Text(
                    text = stringResource(R.string.label_pour_unit),
                    style = MaterialTheme.typography.labelSmall,
                    color = InkOnDark
                )
            }
        }
    }
}

@Composable
private fun StatStrip(state: GameUiState) {
    Surface(
        color = SandSurfaceAlt.copy(alpha = 0.92f),
        border = BorderStroke(1.dp, SandBorder),
        modifier = Modifier.fillMaxWidth()
    ) {
        Row(
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.spacedBy(8.dp),
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 12.dp, vertical = 8.dp)
        ) {
            StatCard(
                label = stringResource(R.string.label_water),
                value = stringResource(R.string.value_plain, state.allowanceLeft),
                accent = PondWater,
                compact = true,
                modifier = Modifier.weight(1f)
            )
            StatCard(
                label = stringResource(R.string.label_herd),
                value = stringResource(R.string.value_fraction, state.herdSaved, state.herdTotal),
                accent = Sage,
                compact = true,
                modifier = Modifier.weight(1f)
            )
            if (state.strain > 0) {
                StatCard(
                    label = stringResource(R.string.label_strain),
                    value = stringResource(R.string.value_fraction, state.strain, 3),
                    accent = WarningClay,
                    compact = true,
                    modifier = Modifier.weight(1f)
                )
            }
            StatCard(
                label = stringResource(R.string.label_season),
                value = if (state.storm) {
                    stringResource(R.string.label_season_dry)
                } else {
                    stringResource(R.string.label_season_green)
                },
                accent = Terracotta,
                compact = true,
                modifier = Modifier.weight(1f)
            )
        }
    }
}

@Composable
private fun ControlsPanel(
    state: GameUiState,
    onForecast: () -> Unit,
    onLure: () -> Unit,
    onAdvance: () -> Unit
) {
    Surface(
        shape = RoundedCornerShape(topStart = 24.dp, topEnd = 24.dp),
        color = SandSurface.copy(alpha = 0.96f),
        border = BorderStroke(1.dp, SandBorder),
        shadowElevation = 14.dp,
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            modifier = Modifier
                .fillMaxWidth()
                .padding(horizontal = 20.dp, vertical = 14.dp)
        ) {
            if (state.assistActive) {
                Text(
                    text = stringResource(R.string.label_assist),
                    style = MaterialTheme.typography.labelSmall,
                    color = Terracotta
                )
                Spacer(modifier = Modifier.height(6.dp))
            }
            Row(
                horizontalArrangement = Arrangement.spacedBy(12.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                val forecastState = if (state.forecastOn) {
                    stringResource(R.string.state_forecast_on)
                } else {
                    stringResource(R.string.state_forecast_off)
                }
                TrailOutlineButton(
                    text = stringResource(R.string.cta_forecast),
                    onClick = onForecast,
                    active = state.forecastOn,
                    modifier = Modifier
                        .weight(1f)
                        .semantics { stateDescription = forecastState }
                )
                TrailOutlineButton(
                    text = stringResource(R.string.value_lure, state.luresLeft),
                    onClick = onLure,
                    enabled = state.luresLeft > 0 && state.phase == GamePhase.IDLE,
                    active = state.lureArmed,
                    modifier = Modifier.weight(1f)
                )
            }
            Spacer(modifier = Modifier.height(10.dp))
            Text(
                text = if (state.tutorial) {
                    stringResource(R.string.tutorial_hint)
                } else {
                    stringResource(R.string.game_hint)
                },
                style = MaterialTheme.typography.bodyLarge,
                color = InkSecondary,
                textAlign = TextAlign.Center,
                modifier = Modifier.fillMaxWidth()
            )
            Spacer(modifier = Modifier.height(10.dp))
            PrairieButton(
                text = stringResource(R.string.cta_go),
                onClick = onAdvance,
                enabled = state.phase == GamePhase.IDLE,
                tone = ButtonTone.Water,
                textStyle = MaterialTheme.typography.displaySmall.copy(
                    fontSize = 30.sp,
                    letterSpacing = 6.sp
                ),
                modifier = Modifier.fillMaxWidth()
            )
            Spacer(modifier = Modifier.height(36.dp))
        }
    }
}
