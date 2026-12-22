package com.niwpuku6.quzkit.domain.usecase

import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.domain.model.BoardState
import com.niwpuku6.quzkit.domain.model.HerdMove
import com.niwpuku6.quzkit.domain.model.PrairieMap
import com.niwpuku6.quzkit.domain.model.RoundStatus
import com.niwpuku6.quzkit.domain.model.Stage
import com.niwpuku6.quzkit.domain.model.TurnOutcome

class ResolveTurnUseCase {

    operator fun invoke(board: BoardState): TurnOutcome {
        val stage = board.stage
        val depths = LinkedHashMap(board.depths)
        val animals = LinkedHashMap(board.animals)
        var allowance = board.allowanceLeft
        var strain = board.strain
        var strainedNode = -1
        val moves = ArrayList<HerdMove>()
        val storm = board.stormThisTurn

        applyFlow(stage, board.sluiceOpen, depths)
        applyEvaporation(stage, depths, storm)

        val stops = animals.keys
            .filter { it != PrairieMap.RESERVE && (animals[it] ?: 0) > 0 }
            .sortedBy { PrairieMap.steps(stage, it) }

        var seepRefunded = false
        var blocked = false
        for (node in stops) {
            val here = animals[node] ?: 0
            if (here <= 0) continue
            val target = chooseTarget(stage, depths, node, board.luredNode)
            if (target < 0) {
                if ((depths[node] ?: 0) < GameConfig.THIRST_DEPTH) {
                    blocked = true
                    if (strainedNode < 0) strainedNode = node
                }
                continue
            }
            val moved = minOf(here, GameConfig.FORD_CAPACITY)
            animals[node] = here - moved
            animals[target] = (animals[target] ?: 0) + moved
            if (target != PrairieMap.RESERVE) {
                val drunk = moved * GameConfig.DRINK_PER_ANIMAL
                depths[target] = maxOf(0, (depths[target] ?: 0) - drunk)
            }
            if (target == PrairieMap.SEEP && !seepRefunded) {
                allowance += GameConfig.SEEP_REFUND
                seepRefunded = true
            }
            moves.add(HerdMove(node, target, moved))
        }
        if (blocked) strain += 1

        val saved = animals[PrairieMap.RESERVE] ?: 0
        val outside = stage.animals - saved
        val everyPondDry = PrairieMap.waterNodes(stage).all { (depths[it] ?: 0) == 0 }
        val status = when {
            saved >= stage.animals -> RoundStatus.WIN
            strain >= GameConfig.STRAIN_LIMIT -> RoundStatus.LOSS_STRAIN
            allowance <= 0 && everyPondDry && outside > 0 -> RoundStatus.LOSS_DRY
            board.turn >= stage.turnLimit -> RoundStatus.LOSS_SEASON
            else -> RoundStatus.RUNNING
        }

        val next = board.copy(
            turn = if (status == RoundStatus.RUNNING) board.turn + 1 else board.turn,
            depths = depths,
            animals = animals,
            allowanceLeft = allowance,
            strain = strain,
            luredNode = -1
        )
        return TurnOutcome(next, moves, status, strainedNode)
    }

    private fun applyFlow(stage: Stage, open: List<Boolean>, depths: MutableMap<Int, Int>) {
        PrairieMap.sluices(stage).forEachIndexed { index, pair ->
            if (open.getOrElse(index) { false }) {
                val upper = depths[pair.first] ?: 0
                val lower = depths[pair.second] ?: 0
                if (upper > lower) {
                    val moved = minOf(GameConfig.FLOW_CAP, (upper - lower + 1) / 2)
                    depths[pair.first] = upper - moved
                    depths[pair.second] = minOf(GameConfig.MAX_DEPTH, lower + moved)
                }
            }
        }
    }

    private fun applyEvaporation(stage: Stage, depths: MutableMap<Int, Int>, storm: Boolean) {
        for (node in PrairieMap.waterNodes(stage)) {
            val depth = depths[node] ?: 0
            if (depth <= 0) continue
            val loss = if (node == PrairieMap.SEEP) {
                GameConfig.EVAP_BASE
            } else {
                val base = if (depth <= GameConfig.SHALLOW_LIMIT) {
                    GameConfig.EVAP_BASE + 1
                } else {
                    GameConfig.EVAP_BASE
                }
                if (storm) base * GameConfig.STORM_MULTIPLIER else base
            }
            depths[node] = maxOf(0, depth - loss)
        }
    }

    fun chooseTarget(
        stage: Stage,
        depths: Map<Int, Int>,
        node: Int,
        luredNode: Int
    ): Int {
        var best = -1
        var bestScore = Int.MIN_VALUE
        for (candidate in PrairieMap.successors(stage, node)) {
            val viable = if (candidate == PrairieMap.RESERVE) {
                (depths[PrairieMap.lastPond(stage)] ?: 0) >= GameConfig.CROSSING_DEPTH
            } else {
                (depths[candidate] ?: 0) >= GameConfig.THIRST_DEPTH
            }
            if (!viable) continue
            val pseudo = if (candidate == PrairieMap.RESERVE) {
                GameConfig.RESERVE_PSEUDO_DEPTH
            } else {
                depths[candidate] ?: 0
            }
            var score = pseudo * 10 - PrairieMap.steps(stage, candidate) * 3
            if (candidate == luredNode) score += GameConfig.LURE_BONUS
            if (score > bestScore) {
                bestScore = score
                best = candidate
            }
        }
        return best
    }
}
