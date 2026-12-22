package com.niwpuku6.quzkit.presentation.menu

import androidx.compose.animation.core.Spring
import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.animation.core.spring
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxHeight
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.offset
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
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
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.ui.EmptyNote
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.PrairieButton
import com.niwpuku6.quzkit.core.ui.SectionLabel
import com.niwpuku6.quzkit.core.ui.StatCard
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton

@Composable
fun MenuScreen(
    factory: AppViewModelFactory,
    onPlay: (Int) -> Unit,
    onLevels: () -> Unit,
    onRules: () -> Unit,
    onSettings: () -> Unit,
    modifier: Modifier = Modifier
) {
    val menuViewModel: MenuViewModel = viewModel(factory = factory)
    val state by menuViewModel.state.collectAsStateWithLifecycle()
    var revealed by remember { mutableStateOf(false) }
    LaunchedEffect(Unit) {
        menuViewModel.refresh()
        revealed = true
    }
    MenuContent(
        state = state,
        revealed = revealed,
        onPlay = { onPlay(state.nextStage) },
        onLevels = onLevels,
        onRules = onRules,
        onSettings = onSettings,
        modifier = modifier
    )
}

@Composable
private fun MenuContent(
    state: MenuUiState,
    revealed: Boolean,
    onPlay: () -> Unit,
    onLevels: () -> Unit,
    onRules: () -> Unit,
    onSettings: () -> Unit,
    modifier: Modifier = Modifier
) {
    val reveal by animateFloatAsState(
        targetValue = if (revealed) 1f else 0f,
        animationSpec = spring(dampingRatio = 0.7f, stiffness = Spring.StiffnessMediumLow)
    )
    PrairieBackdrop(
        overlay = listOf(
            Color(0x33FAF5EC),
            Color(0x1AF2EAD8),
            Color(0xCCFAF5EC)
        ),
        modifier = modifier
    ) {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
        ) {
            Box(
                modifier = Modifier
                    .fillMaxWidth()
                    .weight(0.56f)
            ) {
                Image(
                    painter = painterResource(R.drawable.logo),
                    contentDescription = stringResource(R.string.cd_logo),
                    contentScale = ContentScale.Fit,
                    modifier = Modifier
                        .align(Alignment.TopCenter)
                        .padding(top = 24.dp)
                        .size(112.dp)
                )
                Image(
                    painter = painterResource(R.drawable.sprite_1),
                    contentDescription = stringResource(R.string.cd_bison),
                    contentScale = ContentScale.Fit,
                    modifier = Modifier
                        .align(Alignment.BottomStart)
                        .padding(start = 22.dp, bottom = 14.dp)
                        .size(92.dp)
                )
                Image(
                    painter = painterResource(R.drawable.sprite_4),
                    contentDescription = null,
                    contentScale = ContentScale.Fit,
                    modifier = Modifier
                        .align(Alignment.BottomEnd)
                        .padding(end = 20.dp, bottom = 12.dp)
                        .size(64.dp)
                )
                SectionLabel(
                    text = stringResource(R.string.menu_tagline),
                    modifier = Modifier
                        .align(Alignment.BottomCenter)
                        .padding(bottom = 6.dp)
                )
            }
            Surface(
                shape = RoundedCornerShape(topStart = 28.dp, topEnd = 28.dp),
                color = SandSurface.copy(alpha = 0.96f),
                border = BorderStroke(1.dp, SandBorder),
                shadowElevation = 16.dp,
                modifier = Modifier
                    .fillMaxWidth()
                    .weight(0.44f)
                    .offset(y = ((1f - reveal) * 28f).dp)
                    .alpha(0.15f + reveal * 0.85f)
            ) {
                MenuSheet(
                    state = state,
                    onPlay = onPlay,
                    onLevels = onLevels,
                    onRules = onRules,
                    onSettings = onSettings
                )
            }
        }
    }
}

@Composable
private fun MenuSheet(
    state: MenuUiState,
    onPlay: () -> Unit,
    onLevels: () -> Unit,
    onRules: () -> Unit,
    onSettings: () -> Unit
) {
    val showStars = state.totalStars > 0
    val showWater = state.bestWater > 0
    val visibleCards = 1 + (if (showStars) 1 else 0) + (if (showWater) 1 else 0)
    Column(
        horizontalAlignment = Alignment.CenterHorizontally,
        modifier = Modifier
            .fillMaxSize()
            .padding(horizontal = 22.dp, vertical = 18.dp)
    ) {
        Text(
            text = stringResource(R.string.app_title),
            style = MaterialTheme.typography.headlineMedium,
            color = InkPrimary,
            textAlign = TextAlign.Center
        )
        Spacer(modifier = Modifier.height(10.dp))
        if (visibleCards >= 2) {
            Row(
                horizontalArrangement = Arrangement.spacedBy(10.dp),
                modifier = Modifier.fillMaxWidth()
            ) {
                StatCard(
                    label = stringResource(R.string.label_next),
                    value = stringResource(R.string.value_plain, state.nextStage),
                    accent = Terracotta,
                    compact = true,
                    modifier = Modifier.weight(1f)
                )
                if (showStars) {
                    StatCard(
                        label = stringResource(R.string.label_stars),
                        value = stringResource(
                            R.string.value_stars_total,
                            state.totalStars,
                            state.maxStars
                        ),
                        accent = Sage,
                        compact = true,
                        modifier = Modifier.weight(1f)
                    )
                }
                if (showWater) {
                    StatCard(
                        label = stringResource(R.string.label_best_water),
                        value = stringResource(R.string.value_plain, state.bestWater),
                        accent = PondWater,
                        compact = true,
                        modifier = Modifier.weight(1f)
                    )
                }
            }
        } else {
            EmptyNote(text = stringResource(R.string.menu_empty))
        }
        Spacer(modifier = Modifier.weight(1f))
        Text(
            text = stringResource(R.string.menu_hint),
            style = MaterialTheme.typography.bodyLarge,
            color = InkSecondary,
            textAlign = TextAlign.Center,
            modifier = Modifier.fillMaxWidth()
        )
        Spacer(modifier = Modifier.height(10.dp))
        PrairieButton(
            text = stringResource(R.string.cta_play),
            onClick = onPlay,
            iconRes = R.drawable.ic_play,
            modifier = Modifier.fillMaxWidth()
        )
        Spacer(modifier = Modifier.height(12.dp))
        Row(
            horizontalArrangement = Arrangement.spacedBy(12.dp),
            modifier = Modifier.fillMaxWidth()
        ) {
            TrailOutlineButton(
                text = stringResource(R.string.cta_levels),
                onClick = onLevels,
                modifier = Modifier.weight(1f)
            )
            TrailOutlineButton(
                text = stringResource(R.string.cta_rules),
                onClick = onRules,
                modifier = Modifier.weight(1f)
            )
        }
        Spacer(modifier = Modifier.height(6.dp))
        TextButton(
            onClick = onSettings,
            modifier = Modifier
                .fillMaxWidth()
                .height(48.dp)
        ) {
            Text(
                text = stringResource(R.string.cta_settings),
                style = MaterialTheme.typography.labelSmall,
                color = InkSecondary
            )
        }
    }
}
