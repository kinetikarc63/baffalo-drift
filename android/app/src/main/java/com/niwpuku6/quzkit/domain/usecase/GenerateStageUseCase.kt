package com.niwpuku6.quzkit.domain.usecase

import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.domain.model.Stage
import com.niwpuku6.quzkit.domain.model.StageTier
import kotlin.math.ceil
import kotlin.random.Random

class GenerateStageUseCase(private val solveStage: SolveStageUseCase) {

    operator fun invoke(index: Int, attempt: Int, name: String): Stage {
        val tier = tierOf(index)
        val seed = index.toLong() * 7919L xor (attempt.toLong() * 104729L)
        val random = Random(seed)
        repeat(GameConfig.GENERATION_ATTEMPTS) {
            val draft = draft(index, tier, name, seed, random)
            val cost = solveStage(draft)
            if (cost > 0) {
                val allowance = maxOf(
                    GameConfig.MIN_ALLOWANCE,
                    ceil(cost * tier.multiplier).toInt()
                )
                return draft.copy(allowance = allowance, referenceCost = cost)
            }
        }
        return fallback(index, tier, name, seed)
    }

    fun tierOf(index: Int): StageTier = when {
        index <= 2 -> StageTier.TUTORIAL
        index <= 5 -> StageTier.SEASON
        index <= 8 -> StageTier.DETOUR
        else -> StageTier.DROUGHT
    }

    private fun draft(
        index: Int,
        tier: StageTier,
        name: String,
        seed: Long,
        random: Random
    ): Stage = when (tier) {
        StageTier.TUTORIAL -> Stage(
            index = index,
            tier = tier,
            name = name,
            pondCount = 2,
            hasSeep = false,
            animals = random.nextInt(4, 7),
            turnLimit = 10,
            startDepths = listOf(random.nextInt(2, 5), random.nextInt(0, 3)),
            stormEvery = 0,
            allowance = 0,
            referenceCost = 0,
            seed = seed
        )
        StageTier.SEASON -> Stage(
            index = index,
            tier = tier,
            name = name,
            pondCount = 3,
            hasSeep = false,
            animals = random.nextInt(6, 8),
            turnLimit = 12,
            startDepths = listOf(
                random.nextInt(1, 5),
                random.nextInt(0, 4),
                random.nextInt(0, 3)
            ),
            stormEvery = 3,
            allowance = 0,
            referenceCost = 0,
            seed = seed
        )
        StageTier.DETOUR -> Stage(
            index = index,
            tier = tier,
            name = name,
            pondCount = 3,
            hasSeep = true,
            animals = random.nextInt(7, 9),
            turnLimit = 12,
            startDepths = listOf(
                random.nextInt(1, 4),
                random.nextInt(0, 3),
                random.nextInt(0, 3)
            ),
            stormEvery = 3,
            allowance = 0,
            referenceCost = 0,
            seed = seed
        )
        StageTier.DROUGHT -> Stage(
            index = index,
            tier = tier,
            name = name,
            pondCount = 3,
            hasSeep = true,
            animals = random.nextInt(8, 10),
            turnLimit = 12,
            startDepths = listOf(
                random.nextInt(0, 4),
                random.nextInt(0, 3),
                random.nextInt(0, 2)
            ),
            stormEvery = 2,
            allowance = 0,
            referenceCost = 0,
            seed = seed
        )
    }

    private fun fallback(index: Int, tier: StageTier, name: String, seed: Long): Stage = when (tier) {
        StageTier.TUTORIAL -> Stage(
            index, tier, name, 2, false, 4, 10, listOf(3, 1), 0, 30, 16, seed
        )
        StageTier.SEASON -> Stage(
            index, tier, name, 3, false, 6, 12, listOf(3, 2, 1), 3, 38, 24, seed
        )
        StageTier.DETOUR -> Stage(
            index, tier, name, 3, true, 7, 12, listOf(2, 1, 1), 3, 42, 30, seed
        )
        StageTier.DROUGHT -> Stage(
            index, tier, name, 3, true, 8, 12, listOf(2, 1, 0), 2, 46, 34, seed
        )
    }
}
