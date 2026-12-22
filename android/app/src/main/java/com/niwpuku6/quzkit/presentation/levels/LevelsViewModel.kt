package com.niwpuku6.quzkit.presentation.levels

import androidx.lifecycle.ViewModel
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.data.sample.SampleData
import com.niwpuku6.quzkit.domain.model.StageProgress
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

class LevelsViewModel(
    private val progress: ProgressRepository
) : ViewModel() {

    private val _state = MutableStateFlow<List<StageProgress>>(emptyList())
    val state: StateFlow<List<StageProgress>> = _state.asStateFlow()

    init {
        refresh()
    }

    fun refresh() {
        val unlocked = progress.unlockedStages()
        _state.value = (1..GameConfig.TOTAL_STAGES).map { index ->
            StageProgress(
                index = index,
                name = SampleData.stageName(index),
                unlocked = index <= unlocked,
                stars = progress.starsOf(index),
                bestWaterLeft = progress.bestWaterLeft(index)
            )
        }
    }
}
