package com.niwpuku6.quzkit.presentation.gameover

import androidx.compose.foundation.Image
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
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.alpha
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.navigation.Screen
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.ui.ButtonTone
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.PrairieButton
import com.niwpuku6.quzkit.core.ui.StarRow
import com.niwpuku6.quzkit.core.ui.StatCard
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton
import com.niwpuku6.quzkit.domain.model.RoundStatus

@Composable
fun GameOverScreen(
    factory: AppViewModelFactory,
    outcome: Screen.GameOver,
    onPlayAgain: () -> Unit,
    onNextStage: () -> Unit,
    onMenu: () -> Unit,
    modifier: Modifier = Modifier
) {
    val gameOverViewModel: GameOverViewModel = viewModel(factory = factory)
    val state by gameOverViewModel.state.collectAsStateWithLifecycle()
    LaunchedEffect(outcome) {
        gameOverViewModel.load(outcome.stageIndex, outcome.outcomeId)
    }
    GameOverContent(
        outcome = outcome,
        state = state,
        onPlayAgain = onPlayAgain,
        onNextStage = onNextStage,
        onMenu = onMenu,
        modifier = modifier
    )
}

@Composable
private fun GameOverContent(
    outcome: Screen.GameOver,
    state: GameOverUiState,
    onPlayAgain: () -> Unit,
    onNextStage: () -> Unit,
    onMenu: () -> Unit,
    modifier: Modifier = Modifier
) {
    val status = RoundStatus.entries.getOrElse(outcome.outcomeId) { RoundStatus.LOSS_STRAIN }
    val won = status == RoundStatus.WIN
    val overlay = if (won) {
        listOf(Color(0xE67FA46B), Color(0xF2DCE8CF), Color(0xFAFAF5EC))
    } else {
        listOf(Color(0xE68C4A2B), Color(0xF2E0CBB6), Color(0xFAF2EAD8))
    }
    val titleRes = when (status) {
        RoundStatus.WIN -> R.string.outcome_win
        RoundStatus.LOSS_DRY -> R.string.outcome_dry
        RoundStatus.LOSS_SEASON -> R.string.outcome_season
        else -> R.string.outcome_strain
    }
    PrairieBackdrop(overlay = overlay, modifier = modifier) {
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
                .padding(horizontal = 24.dp, vertical = 18.dp)
        ) {
            Spacer(modifier = Modifier.height(16.dp))
            Box(contentAlignment = Alignment.Center) {
                Image(
                    painter = painterResource(
                        if (won) R.drawable.sprite_5 else R.drawable.sprite_4
                    ),
                    contentDescription = if (won) {
                        stringResource(R.string.cd_reserve)
                    } else {
                        stringResource(R.string.cd_sage)
                    },
                    contentScale = ContentScale.Fit,
                    modifier = Modifier
                        .size(if (won) 120.dp else 110.dp)
                        .alpha(if (won) 1f else 0.72f)
                )
            }
            Spacer(modifier = Modifier.height(14.dp))
            Text(
                text = stringResource(titleRes),
                style = MaterialTheme.typography.headlineMedium,
                color = InkPrimary,
                textAlign = TextAlign.Center
            )
            Spacer(modifier = Modifier.height(10.dp))
            Text(
                text = state.subtitle,
                style = MaterialTheme.typography.bodyLarge,
                color = InkSecondary,
                textAlign = TextAlign.Center
            )
            if (won) {
                Spacer(modifier = Modifier.height(16.dp))
                StarRow(
                    earned = outcome.stars,
                    total = GameConfig.STARS_PER_STAGE
                )
            }
            Spacer(modifier = Modifier.height(18.dp))
            Row(
                horizontalArrangement = Arrangement.spacedBy(10.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                if (outcome.waterLeft > 0) {
                    StatCard(
                        label = stringResource(R.string.stat_water_left),
                        value = stringResource(R.string.value_plain, outcome.waterLeft),
                        accent = PondWater,
                        compact = true,
                        modifier = Modifier.weight(1f)
                    )
                }
                StatCard(
                    label = stringResource(R.string.stat_turns_used),
                    value = stringResource(R.string.value_plain, outcome.turnsUsed),
                    accent = Terracotta,
                    compact = true,
                    modifier = Modifier.weight(1f)
                )
                StatCard(
                    label = stringResource(R.string.stat_herd_saved),
                    value = stringResource(
                        R.string.value_fraction,
                        outcome.herdSaved,
                        outcome.herdTotal
                    ),
                    accent = Sage,
                    compact = true,
                    modifier = Modifier.weight(1f)
                )
            }
            Spacer(modifier = Modifier.weight(1f))
            PrairieButton(
                text = stringResource(R.string.cta_play_again),
                onClick = onPlayAgain,
                iconRes = R.drawable.ic_play,
                modifier = Modifier.fillMaxWidth()
            )
            if (won && state.nextStageAvailable) {
                Spacer(modifier = Modifier.height(12.dp))
                PrairieButton(
                    text = stringResource(R.string.cta_next_stage),
                    onClick = onNextStage,
                    tone = ButtonTone.Sage,
                    height = 56.dp,
                    modifier = Modifier.fillMaxWidth()
                )
            }
            Spacer(modifier = Modifier.height(12.dp))
            TrailOutlineButton(
                text = stringResource(R.string.cta_menu),
                onClick = onMenu,
                modifier = Modifier.fillMaxWidth()
            )
            Spacer(modifier = Modifier.height(24.dp))
        }
    }
}
