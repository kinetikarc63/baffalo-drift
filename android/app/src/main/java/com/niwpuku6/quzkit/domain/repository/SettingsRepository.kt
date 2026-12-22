package com.niwpuku6.quzkit.domain.repository

import com.niwpuku6.quzkit.domain.model.PrairieSettings

interface SettingsRepository {
    fun load(): PrairieSettings
    fun setForecastNumbers(enabled: Boolean)
    fun setDepthBands(enabled: Boolean)
}
