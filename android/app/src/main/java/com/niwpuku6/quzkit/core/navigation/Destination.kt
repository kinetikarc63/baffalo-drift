package com.niwpuku6.quzkit.core.navigation

sealed interface Screen {
    data object Splash : Screen
    data object Menu : Screen
    data class Game(val stageIndex: Int, val token: Int) : Screen
    data class GameOver(
        val stageIndex: Int,
        val outcomeId: Int,
        val stars: Int,
        val waterLeft: Int,
        val turnsUsed: Int,
        val herdSaved: Int,
        val herdTotal: Int
    ) : Screen
    data object Levels : Screen
    data object Rules : Screen
    data object Settings : Screen
}
