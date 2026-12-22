package com.niwpuku6.quzkit.presentation.game

import com.niwpuku6.quzkit.domain.model.StageResult

enum class GamePhase { IDLE, RESOLVING }

data class PondView(
    val nodeId: Int,
    val name: String,
    val depth: Int,
    val ghostDepth: Int,
    val animals: Int,
    val pourEnabled: Boolean,
    val isSeep: Boolean,
    val strained: Boolean,
    val moving: Boolean,
    val lured: Boolean
)

data class SluiceView(
    val index: Int,
    val upperNode: Int,
    val open: Boolean
)

data class GameUiState(
    val loaded: Boolean = false,
    val stageIndex: Int = 1,
    val stageName: String = "",
    val tutorial: Boolean = false,
    val turn: Int = 1,
    val turnLimit: Int = 12,
    val allowanceLeft: Int = 0,
    val allowanceTotal: Int = 0,
    val strain: Int = 0,
    val herdSaved: Int = 0,
    val herdTotal: Int = 0,
    val storm: Boolean = false,
    val forecastOn: Boolean = false,
    val forecastNumbers: Boolean = true,
    val depthBands: Boolean = false,
    val luresLeft: Int = 0,
    val lureArmed: Boolean = false,
    val assistActive: Boolean = false,
    val phase: GamePhase = GamePhase.IDLE,
    val ponds: List<PondView> = emptyList(),
    val sluices: List<SluiceView> = emptyList()
)

sealed interface GameEvent {
    data class Finished(val result: StageResult) : GameEvent
}
