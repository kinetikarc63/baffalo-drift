package com.niwpuku6.quzkit.presentation.menu

import androidx.lifecycle.ViewModel
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

class MenuViewModel(
    private val progress: ProgressRepository
) : ViewModel() {

    private val _state = MutableStateFlow(MenuUiState())
    val state: StateFlow<MenuUiState> = _state.asStateFlow()

    init {
        refresh()
    }

    fun refresh() {
        val unlocked = progress.unlockedStages()
        var best = 0
        for (index in 1..GameConfig.TOTAL_STAGES) {
            val water = progress.bestWaterLeft(index)
            if (water > best) best = water
        }
        val stars = progress.totalStars()
        _state.update {
            it.copy(
                nextStage = unlocked,
                totalStars = stars,
                maxStars = GameConfig.TOTAL_STARS,
                bestWater = best
            )
        }
    }

    fun nextStageIndex(): Int = _state.value.nextStage
}
