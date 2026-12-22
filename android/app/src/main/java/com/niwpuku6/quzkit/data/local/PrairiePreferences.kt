package com.niwpuku6.quzkit.data.local

import android.content.Context
import android.content.SharedPreferences

class PrairiePreferences(context: Context) {

    private val store: SharedPreferences =
        context.getSharedPreferences(STORE_NAME, Context.MODE_PRIVATE)

    fun unlocked(): Int = store.getInt(KEY_UNLOCKED, 1)

    fun setUnlocked(value: Int) {
        store.edit().putInt(KEY_UNLOCKED, value).apply()
    }

    fun stars(index: Int): Int = store.getInt(KEY_STARS + index, 0)

    fun setStars(index: Int, value: Int) {
        store.edit().putInt(KEY_STARS + index, value).apply()
    }

    fun bestWater(index: Int): Int = store.getInt(KEY_BEST + index, 0)

    fun setBestWater(index: Int, value: Int) {
        store.edit().putInt(KEY_BEST + index, value).apply()
    }

    fun attempt(index: Int): Int = store.getInt(KEY_ATTEMPT + index, 0)

    fun setAttempt(index: Int, value: Int) {
        store.edit().putInt(KEY_ATTEMPT + index, value).apply()
    }

    fun forecastNumbers(): Boolean = store.getBoolean(KEY_FORECAST, true)

    fun setForecastNumbers(value: Boolean) {
        store.edit().putBoolean(KEY_FORECAST, value).apply()
    }

    fun depthBands(): Boolean = store.getBoolean(KEY_BANDS, false)

    fun setDepthBands(value: Boolean) {
        store.edit().putBoolean(KEY_BANDS, value).apply()
    }

    fun clearProgress(total: Int) {
        val editor = store.edit()
        editor.putInt(KEY_UNLOCKED, 1)
        for (index in 1..total) {
            editor.remove(KEY_STARS + index)
            editor.remove(KEY_BEST + index)
            editor.remove(KEY_ATTEMPT + index)
        }
        editor.apply()
    }

    private companion object {
        const val STORE_NAME = "baffalo_drift_prairie"
        const val KEY_UNLOCKED = "unlocked_stages"
        const val KEY_STARS = "stage_stars_"
        const val KEY_BEST = "stage_best_water_"
        const val KEY_ATTEMPT = "stage_attempt_"
        const val KEY_FORECAST = "setting_forecast_numbers"
        const val KEY_BANDS = "setting_depth_bands"
    }
}
