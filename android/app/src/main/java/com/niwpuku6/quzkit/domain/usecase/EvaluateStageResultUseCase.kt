package com.niwpuku6.quzkit.domain.usecase

import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.domain.model.BoardState
import com.niwpuku6.quzkit.domain.model.RoundStatus
import com.niwpuku6.quzkit.domain.model.StageResult

class EvaluateStageResultUseCase {

    operator fun invoke(board: BoardState, status: RoundStatus): StageResult {
        val stage = board.stage
        val stars = if (status == RoundStatus.WIN) {
            val ratio = board.allowanceLeft.toFloat() / maxOf(1, stage.allowance).toFloat()
            when {
                ratio >= GameConfig.STAR_THREE_RATIO -> 3
                ratio >= GameConfig.STAR_TWO_RATIO -> 2
                else -> 1
            }
        } else {
            0
        }
        return StageResult(
            stageIndex = stage.index,
            status = status,
            stars = stars,
            waterLeft = board.allowanceLeft,
            turnsUsed = board.turn,
            herdSaved = board.herdSaved(),
            herdTotal = stage.animals
        )
    }
}
