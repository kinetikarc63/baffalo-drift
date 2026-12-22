package com.niwpuku6.quzkit.domain.model

enum class StageTier(val multiplier: Float) {
    TUTORIAL(1.80f),
    SEASON(1.55f),
    DETOUR(1.40f),
    DROUGHT(1.30f)
}

data class Stage(
    val index: Int,
    val tier: StageTier,
    val name: String,
    val pondCount: Int,
    val hasSeep: Boolean,
    val animals: Int,
    val turnLimit: Int,
    val startDepths: List<Int>,
    val stormEvery: Int,
    val allowance: Int,
    val referenceCost: Int,
    val seed: Long
) {
    val stormy: Boolean
        get() = stormEvery > 0

    fun stormOn(turn: Int): Boolean = stormEvery > 0 && turn % stormEvery == 0
}
