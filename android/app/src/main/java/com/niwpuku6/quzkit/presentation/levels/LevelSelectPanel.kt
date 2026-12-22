package com.niwpuku6.quzkit.presentation.levels

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.grid.GridCells
import androidx.compose.foundation.lazy.grid.LazyVerticalGrid
import androidx.compose.foundation.lazy.grid.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.semantics.stateDescription
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.SandSurfaceAlt
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.ScreenHeader
import com.niwpuku6.quzkit.core.ui.StarRow
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton
import com.niwpuku6.quzkit.domain.model.StageProgress

@Composable
fun LevelSelectPanel(
    factory: AppViewModelFactory,
    onStage: (Int) -> Unit,
    onMenu: () -> Unit,
    modifier: Modifier = Modifier
) {
    val levelsViewModel: LevelsViewModel = viewModel(factory = factory)
    val stages by levelsViewModel.state.collectAsStateWithLifecycle()
    LaunchedEffect(Unit) {
        levelsViewModel.refresh()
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
                title = stringResource(R.string.label_stages),
                subtitle = null,
                onHome = onMenu
            )
            LazyVerticalGrid(
                columns = GridCells.Fixed(2),
                contentPadding = PaddingValues(16.dp),
                horizontalArrangement = Arrangement.spacedBy(12.dp),
                verticalArrangement = Arrangement.spacedBy(12.dp),
                modifier = Modifier
                    .weight(1f)
                    .fillMaxWidth()
            ) {
                items(stages) { stage ->
                    StageTile(stage = stage, onStage = onStage)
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
}

@Composable
private fun StageTile(
    stage: StageProgress,
    onStage: (Int) -> Unit
) {
    val locked = !stage.unlocked
    val stateLabel = if (locked) {
        stringResource(R.string.state_stage_locked)
    } else {
        stringResource(R.string.state_stage_open)
    }
    Surface(
        shape = RoundedCornerShape(16.dp),
        color = if (locked) SandSurfaceAlt.copy(alpha = 0.55f) else SandSurface,
        border = BorderStroke(1.dp, SandBorder),
        shadowElevation = if (locked) 0.dp else 6.dp,
        modifier = Modifier
            .fillMaxWidth()
            .height(118.dp)
            .clickable(enabled = !locked) { onStage(stage.index) }
            .semantics { stateDescription = stateLabel }
    ) {
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            verticalArrangement = Arrangement.Center,
            modifier = Modifier
                .fillMaxSize()
                .padding(horizontal = 10.dp, vertical = 10.dp)
        ) {
            Text(
                text = stringResource(R.string.value_stage, stage.index),
                style = MaterialTheme.typography.labelSmall,
                color = InkSecondary
            )
            Spacer(modifier = Modifier.height(4.dp))
            Text(
                text = stage.name,
                style = MaterialTheme.typography.titleMedium,
                color = if (locked) InkMuted else InkPrimary,
                maxLines = 1
            )
            Spacer(modifier = Modifier.height(8.dp))
            if (locked) {
                Icon(
                    painter = painterResource(R.drawable.ic_lock),
                    contentDescription = null,
                    tint = InkMuted,
                    modifier = Modifier.size(20.dp)
                )
                Spacer(modifier = Modifier.height(4.dp))
                Text(
                    text = stringResource(R.string.label_locked),
                    style = MaterialTheme.typography.labelSmall,
                    color = InkMuted
                )
            } else {
                StarRow(
                    earned = stage.stars,
                    total = GameConfig.STARS_PER_STAGE,
                    starSize = 18.dp
                )
                if (stage.bestWaterLeft > 0) {
                    Spacer(modifier = Modifier.height(5.dp))
                    Text(
                        text = stringResource(R.string.value_stage_water, stage.bestWaterLeft),
                        style = MaterialTheme.typography.labelSmall,
                        color = PondWater
                    )
                }
            }
        }
    }
}
