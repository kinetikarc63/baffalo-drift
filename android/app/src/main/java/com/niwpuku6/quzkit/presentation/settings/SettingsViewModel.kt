package com.niwpuku6.quzkit.presentation.settings

import androidx.lifecycle.ViewModel
import com.niwpuku6.quzkit.domain.model.PrairieSettings
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import com.niwpuku6.quzkit.domain.repository.SettingsRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

class SettingsViewModel(
    private val settings: SettingsRepository,
    private val progress: ProgressRepository
) : ViewModel() {

    private val _state = MutableStateFlow(PrairieSettings())
    val state: StateFlow<PrairieSettings> = _state.asStateFlow()

    init {
        refresh()
    }

    fun refresh() {
        _state.value = settings.load()
    }

    fun setForecastNumbers(enabled: Boolean) {
        settings.setForecastNumbers(enabled)
        _state.update { it.copy(forecastNumbers = enabled) }
    }

    fun setDepthBands(enabled: Boolean) {
        settings.setDepthBands(enabled)
        _state.update { it.copy(depthBands = enabled) }
    }

    fun resetProgress() {
        progress.reset()
    }
}
