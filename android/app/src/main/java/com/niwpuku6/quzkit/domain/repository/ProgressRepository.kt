package com.niwpuku6.quzkit.domain.repository

import com.niwpuku6.quzkit.domain.model.StageResult

interface ProgressRepository {
    fun unlockedStages(): Int
    fun starsOf(index: Int): Int
    fun totalStars(): Int
    fun bestWaterLeft(index: Int): Int
    fun attemptOf(index: Int): Int
    fun beginAttempt(index: Int): Int
    fun record(result: StageResult)
    fun reset()
}
