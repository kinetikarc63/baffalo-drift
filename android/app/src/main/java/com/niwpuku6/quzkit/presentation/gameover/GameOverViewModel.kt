package com.niwpuku6.quzkit.presentation.gameover

import androidx.lifecycle.ViewModel
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.data.sample.SampleData
import com.niwpuku6.quzkit.domain.model.RoundStatus
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

data class GameOverUiState(
    val subtitle: String = "",
    val totalStars: Int = 0,
    val maxStars: Int = GameConfig.TOTAL_STARS,
    val nextStageAvailable: Boolean = false,
    val bestWater: Int = 0
)

class GameOverViewModel(
    private val progress: ProgressRepository
) : ViewModel() {

    private val _state = MutableStateFlow(GameOverUiState())
    val state: StateFlow<GameOverUiState> = _state.asStateFlow()

    fun load(stageIndex: Int, outcomeId: Int) {
        val status = RoundStatus.entries.getOrElse(outcomeId) { RoundStatus.LOSS_STRAIN }
        val lines = when (status) {
            RoundStatus.WIN -> SampleData.winLines
            RoundStatus.LOSS_DRY -> SampleData.dryLines
            RoundStatus.LOSS_SEASON -> SampleData.seasonLines
            else -> SampleData.strainLines
        }
        val unlocked = progress.unlockedStages()
        _state.update {
            it.copy(
                subtitle = SampleData.lineFor(lines, stageIndex + progress.starsOf(stageIndex)),
                totalStars = progress.totalStars(),
                maxStars = GameConfig.TOTAL_STARS,
                nextStageAvailable = stageIndex < GameConfig.TOTAL_STAGES &&
                    unlocked > stageIndex,
                bestWater = progress.bestWaterLeft(stageIndex)
            )
        }
    }
}
