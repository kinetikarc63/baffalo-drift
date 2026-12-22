package com.niwpuku6.quzkit.domain.model

object PrairieMap {
    const val TRAILHEAD = 0
    const val POND_A = 1
    const val POND_B = 2
    const val POND_C = 3
    const val RESERVE = 4
    const val SEEP = 5

    fun ponds(stage: Stage): List<Int> =
        if (stage.pondCount == 2) listOf(POND_A, POND_B) else listOf(POND_A, POND_B, POND_C)

    fun waterNodes(stage: Stage): List<Int> =
        if (stage.hasSeep) ponds(stage) + SEEP else ponds(stage)

    fun lastPond(stage: Stage): Int = ponds(stage).last()

    fun steps(stage: Stage, node: Int): Int {
        if (node == RESERVE) return 0
        if (node == SEEP) return 3
        return if (stage.pondCount == 2) {
            when (node) {
                POND_B -> 1
                POND_A -> 2
                else -> 3
            }
        } else {
            when (node) {
                POND_C -> 1
                POND_B -> 2
                POND_A -> 3
                else -> 4
            }
        }
    }

    fun successors(stage: Stage, node: Int): List<Int> = when (node) {
        TRAILHEAD -> listOf(POND_A)
        POND_A -> listOf(POND_B)
        POND_B -> when {
            stage.pondCount == 2 -> listOf(RESERVE)
            stage.hasSeep -> listOf(POND_C, SEEP)
            else -> listOf(POND_C)
        }
        SEEP -> listOf(POND_C)
        POND_C -> listOf(RESERVE)
        else -> emptyList()
    }

    fun directSuccessor(stage: Stage, node: Int): Int =
        successors(stage, node).firstOrNull() ?: RESERVE

    fun sluices(stage: Stage): List<Pair<Int, Int>> =
        if (stage.pondCount == 2) {
            listOf(POND_A to POND_B)
        } else {
            listOf(POND_A to POND_B, POND_B to POND_C)
        }
}
