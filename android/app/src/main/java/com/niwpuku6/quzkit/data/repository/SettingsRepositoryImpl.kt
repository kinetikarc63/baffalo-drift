package com.niwpuku6.quzkit.data.repository

import com.niwpuku6.quzkit.data.local.PrairiePreferences
import com.niwpuku6.quzkit.domain.model.PrairieSettings
import com.niwpuku6.quzkit.domain.repository.SettingsRepository

class SettingsRepositoryImpl(
    private val preferences: PrairiePreferences
) : SettingsRepository {

    override fun load(): PrairieSettings = PrairieSettings(
        forecastNumbers = preferences.forecastNumbers(),
        depthBands = preferences.depthBands()
    )

    override fun setForecastNumbers(enabled: Boolean) {
        preferences.setForecastNumbers(enabled)
    }

    override fun setDepthBands(enabled: Boolean) {
        preferences.setDepthBands(enabled)
    }
}
