package com.niwpuku6.quzkit.data.repository

import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.data.local.PrairiePreferences
import com.niwpuku6.quzkit.domain.model.StageResult
import com.niwpuku6.quzkit.domain.repository.ProgressRepository

class ProgressRepositoryImpl(
    private val preferences: PrairiePreferences
) : ProgressRepository {

    override fun unlockedStages(): Int =
        preferences.unlocked().coerceIn(1, GameConfig.TOTAL_STAGES)

    override fun starsOf(index: Int): Int = preferences.stars(index)

    override fun totalStars(): Int {
        var total = 0
        for (index in 1..GameConfig.TOTAL_STAGES) {
            total += preferences.stars(index)
        }
        return total
    }

    override fun bestWaterLeft(index: Int): Int = preferences.bestWater(index)

    override fun attemptOf(index: Int): Int = preferences.attempt(index)

    override fun beginAttempt(index: Int): Int {
        val next = preferences.attempt(index) + 1
        preferences.setAttempt(index, next)
        return next
    }

    override fun record(result: StageResult) {
        if (!result.won) return
        if (result.stars > preferences.stars(result.stageIndex)) {
            preferences.setStars(result.stageIndex, result.stars)
        }
        if (result.waterLeft > preferences.bestWater(result.stageIndex)) {
            preferences.setBestWater(result.stageIndex, result.waterLeft)
        }
        val next = result.stageIndex + 1
        if (next <= GameConfig.TOTAL_STAGES && next > preferences.unlocked()) {
            preferences.setUnlocked(next)
        }
    }

    override fun reset() {
        preferences.clearProgress(GameConfig.TOTAL_STAGES)
    }
}
