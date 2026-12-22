package com.niwpuku6.quzkit.domain.model

import com.niwpuku6.quzkit.core.config.GameConfig

enum class RoundStatus { RUNNING, WIN, LOSS_STRAIN, LOSS_DRY, LOSS_SEASON }

data class HerdMove(val from: Int, val to: Int, val count: Int)

data class BoardState(
    val stage: Stage,
    val turn: Int,
    val depths: Map<Int, Int>,
    val animals: Map<Int, Int>,
    val sluiceOpen: List<Boolean>,
    val allowanceLeft: Int,
    val strain: Int,
    val luresLeft: Int,
    val luredNode: Int
) {
    val stormThisTurn: Boolean
        get() = stage.stormOn(turn)

    fun depthOf(node: Int): Int = depths[node] ?: 0

    fun animalsAt(node: Int): Int = animals[node] ?: 0

    fun herdSaved(): Int = animalsAt(PrairieMap.RESERVE)

    fun pourable(node: Int): Boolean =
        allowanceLeft > 0 && depthOf(node) < GameConfig.MAX_DEPTH

    companion object {
        fun initial(stage: Stage): BoardState {
            val depths = LinkedHashMap<Int, Int>()
            PrairieMap.ponds(stage).forEachIndexed { index, node ->
                depths[node] = stage.startDepths.getOrElse(index) { 0 }
            }
            if (stage.hasSeep) {
                depths[PrairieMap.SEEP] = 0
            }
            val animals = LinkedHashMap<Int, Int>()
            animals[PrairieMap.TRAILHEAD] = stage.animals
            return BoardState(
                stage = stage,
                turn = 1,
                depths = depths,
                animals = animals,
                sluiceOpen = List(PrairieMap.sluices(stage).size) { false },
                allowanceLeft = stage.allowance,
                strain = 0,
                luresLeft = GameConfig.LURES_PER_STAGE,
                luredNode = -1
            )
        }
    }
}

data class TurnOutcome(
    val board: BoardState,
    val moves: List<HerdMove>,
    val status: RoundStatus,
    val strainedNode: Int
)

data class TurnPreview(
    val depths: Map<Int, Int>,
    val destinations: Map<Int, Int>,
    val strain: Int,
    val storm: Boolean
)

data class StageResult(
    val stageIndex: Int,
    val status: RoundStatus,
    val stars: Int,
    val waterLeft: Int,
    val turnsUsed: Int,
    val herdSaved: Int,
    val herdTotal: Int
) {
    val won: Boolean
        get() = status == RoundStatus.WIN
}

data class StageProgress(
    val index: Int,
    val name: String,
    val unlocked: Boolean,
    val stars: Int,
    val bestWaterLeft: Int
)

data class PrairieSettings(
    val forecastNumbers: Boolean = true,
    val depthBands: Boolean = false
)
