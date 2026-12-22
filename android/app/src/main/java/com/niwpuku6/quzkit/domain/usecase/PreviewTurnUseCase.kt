package com.niwpuku6.quzkit.domain.usecase

import com.niwpuku6.quzkit.domain.model.BoardState
import com.niwpuku6.quzkit.domain.model.PrairieMap
import com.niwpuku6.quzkit.domain.model.TurnPreview

class PreviewTurnUseCase(private val resolveTurn: ResolveTurnUseCase) {

    operator fun invoke(board: BoardState): TurnPreview {
        val copy = board.copy(
            depths = LinkedHashMap(board.depths),
            animals = LinkedHashMap(board.animals)
        )
        val outcome = resolveTurn(copy)
        val destinations = LinkedHashMap<Int, Int>()
        for (move in outcome.moves) {
            destinations[move.from] = move.to
        }
        val projected = LinkedHashMap<Int, Int>()
        for (node in PrairieMap.waterNodes(board.stage)) {
            projected[node] = outcome.board.depthOf(node)
        }
        return TurnPreview(
            depths = projected,
            destinations = destinations,
            strain = outcome.board.strain,
            storm = board.stormThisTurn
        )
    }
}
