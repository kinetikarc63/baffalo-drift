package com.niwpuku6.quzkit.domain.usecase

import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.domain.model.BoardState
import com.niwpuku6.quzkit.domain.model.PrairieMap
import com.niwpuku6.quzkit.domain.model.RoundStatus
import com.niwpuku6.quzkit.domain.model.Stage

class SolveStageUseCase(private val resolveTurn: ResolveTurnUseCase) {

    fun plan(board: BoardState): List<Int> {
        val stage = board.stage
        val storm = board.stormThisTurn
        val needs = LinkedHashMap<Int, Int>()
        val stops = board.animals.keys
            .filter { it != PrairieMap.RESERVE && board.animalsAt(it) > 0 }
            .sortedByDescending { PrairieMap.steps(stage, it) }
        for (node in stops) {
            val moved = minOf(board.animalsAt(node), GameConfig.FORD_CAPACITY)
            val target = PrairieMap.directSuccessor(stage, node)
            if (target == PrairieMap.RESERVE) {
                val pond = PrairieMap.lastPond(stage)
                val want = preEvap(GameConfig.CROSSING_DEPTH, storm)
                needs[pond] = maxOf(needs[pond] ?: 0, want)
            } else {
                val desired = minOf(GameConfig.MAX_DEPTH, GameConfig.THIRST_DEPTH + moved)
                val want = preEvap(desired, storm)
                needs[target] = maxOf(needs[target] ?: 0, want)
            }
        }
        val pours = ArrayList<Int>()
        for (entry in needs) {
            var missing = entry.value - board.depthOf(entry.key)
            while (missing > 0 && pours.size < board.allowanceLeft) {
                pours.add(entry.key)
                missing -= 1
            }
        }
        return pours
    }

    operator fun invoke(stage: Stage): Int {
        var board = BoardState.initial(stage).copy(allowanceLeft = SOLVER_BUDGET)
        var spent = 0
        var guard = 0
        while (guard <= stage.turnLimit) {
            guard += 1
            val pours = plan(board)
            val depths = LinkedHashMap(board.depths)
            for (node in pours) {
                val current = depths[node] ?: 0
                if (current >= GameConfig.MAX_DEPTH) continue
                depths[node] = current + 1
                spent += 1
            }
            board = board.copy(depths = depths)
            val outcome = resolveTurn(board)
            when (outcome.status) {
                RoundStatus.WIN -> return spent
                RoundStatus.RUNNING -> board = outcome.board
                else -> return -1
            }
        }
        return -1
    }

    private fun preEvap(want: Int, storm: Boolean): Int {
        if (want <= 0) return 0
        for (depth in want..GameConfig.MAX_DEPTH) {
            if (depth - lossAt(depth, storm) >= want) return depth
        }
        return GameConfig.MAX_DEPTH
    }

    private fun lossAt(depth: Int, storm: Boolean): Int {
        val base = if (depth <= GameConfig.SHALLOW_LIMIT) {
            GameConfig.EVAP_BASE + 1
        } else {
            GameConfig.EVAP_BASE
        }
        return if (storm) base * GameConfig.STORM_MULTIPLIER else base
    }

    private companion object {
        const val SOLVER_BUDGET = 9999
    }
}
