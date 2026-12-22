package com.niwpuku6.quzkit.presentation.game

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.niwpuku6.quzkit.core.config.GameConfig
import com.niwpuku6.quzkit.data.sample.SampleData
import com.niwpuku6.quzkit.domain.model.BoardState
import com.niwpuku6.quzkit.domain.model.PrairieMap
import com.niwpuku6.quzkit.domain.model.PrairieSettings
import com.niwpuku6.quzkit.domain.model.RoundStatus
import com.niwpuku6.quzkit.domain.model.TurnOutcome
import com.niwpuku6.quzkit.domain.model.TurnPreview
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import com.niwpuku6.quzkit.domain.repository.SettingsRepository
import com.niwpuku6.quzkit.domain.usecase.EvaluateStageResultUseCase
import com.niwpuku6.quzkit.domain.usecase.GenerateStageUseCase
import com.niwpuku6.quzkit.domain.usecase.PreviewTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.ResolveTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.SolveStageUseCase
import kotlinx.coroutines.Job
import kotlinx.coroutines.channels.Channel
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.receiveAsFlow
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.isActive
import kotlinx.coroutines.launch

class GameViewModel(
    private val progress: ProgressRepository,
    private val settings: SettingsRepository,
    private val generateStage: GenerateStageUseCase,
    private val solveStage: SolveStageUseCase,
    private val resolveTurn: ResolveTurnUseCase,
    private val previewTurn: PreviewTurnUseCase,
    private val evaluateResult: EvaluateStageResultUseCase
) : ViewModel() {

    private val _state = MutableStateFlow(GameUiState())
    val state: StateFlow<GameUiState> = _state.asStateFlow()

    private val _events = Channel<GameEvent>(Channel.BUFFERED)
    val events: Flow<GameEvent> = _events.receiveAsFlow()

    private var board: BoardState? = null
    private var options: PrairieSettings = PrairieSettings()
    private var loadedKey = ""
    private var assistJob: Job? = null
    private var resolveJob: Job? = null
    private var enteredAt = 0L
    private var strainedNode = -1

    fun load(stageIndex: Int, token: Int) {
        val key = stageIndex.toString() + "/" + token.toString()
        if (key == loadedKey) {
            resumeAssist()
            return
        }
        loadedKey = key
        assistJob?.cancel()
        resolveJob?.cancel()
        options = settings.load()
        val attempt = progress.beginAttempt(stageIndex)
        val stage = generateStage(stageIndex, attempt, SampleData.stageName(stageIndex))
        board = BoardState.initial(stage)
        strainedNode = -1
        enteredAt = System.currentTimeMillis()
        _state.value = GameUiState(forecastOn = _state.value.forecastOn)
        publish(GamePhase.IDLE)
        armAssist()
    }

    fun pour(node: Int) {
        val current = board ?: return
        if (_state.value.phase != GamePhase.IDLE) return
        registerInput()
        if (_state.value.lureArmed) {
            if (current.luresLeft > 0 && node != PrairieMap.RESERVE) {
                board = current.copy(
                    luredNode = node,
                    luresLeft = current.luresLeft - 1
                )
                _state.update { it.copy(lureArmed = false) }
                publish(GamePhase.IDLE)
            }
            return
        }
        applyPour(node)
    }

    fun toggleSluice(index: Int) {
        val current = board ?: return
        if (_state.value.phase != GamePhase.IDLE) return
        registerInput()
        val flags = current.sluiceOpen.toMutableList()
        if (index !in flags.indices) return
        flags[index] = !flags[index]
        board = current.copy(sluiceOpen = flags)
        publish(GamePhase.IDLE)
    }

    fun toggleForecast() {
        registerInput()
        _state.update { it.copy(forecastOn = !it.forecastOn) }
        publish(_state.value.phase)
    }

    fun armLure() {
        val current = board ?: return
        if (_state.value.phase != GamePhase.IDLE) return
        registerInput()
        if (current.luresLeft <= 0) return
        _state.update { it.copy(lureArmed = !it.lureArmed) }
        publish(GamePhase.IDLE)
    }

    fun advance() {
        if (_state.value.phase != GamePhase.IDLE) return
        registerInput()
        resolveNow()
    }

    fun restart() {
        val current = board ?: return
        assistJob?.cancel()
        resolveJob?.cancel()
        board = BoardState.initial(current.stage)
        strainedNode = -1
        enteredAt = System.currentTimeMillis()
        _state.update { it.copy(lureArmed = false, assistActive = false) }
        publish(GamePhase.IDLE)
        armAssist()
    }

    fun pause() {
        assistJob?.cancel()
        assistJob = null
    }

    fun resumeAssist() {
        if (_state.value.phase == GamePhase.IDLE && board != null) {
            armAssist()
        }
    }

    override fun onCleared() {
        assistJob?.cancel()
        resolveJob?.cancel()
        super.onCleared()
    }

    private fun applyPour(node: Int) {
        val current = board ?: return
        if (!current.pourable(node)) return
        val depths = LinkedHashMap(current.depths)
        depths[node] = (depths[node] ?: 0) + 1
        board = current.copy(
            depths = depths,
            allowanceLeft = current.allowanceLeft - 1
        )
        publish(GamePhase.IDLE)
    }

    private fun resolveNow() {
        val current = board ?: return
        val outcome: TurnOutcome = resolveTurn(current)
        board = outcome.board
        strainedNode = outcome.strainedNode
        publish(GamePhase.RESOLVING)
        resolveJob?.cancel()
        resolveJob = viewModelScope.launch {
            delay(GameConfig.RESOLVE_ANIM_MS)
            strainedNode = -1
            if (outcome.status == RoundStatus.RUNNING) {
                publish(GamePhase.IDLE)
            } else {
                finish(outcome)
            }
        }
    }

    private fun finish(outcome: TurnOutcome) {
        assistJob?.cancel()
        assistJob = null
        publish(GamePhase.IDLE)
        val result = evaluateResult(outcome.board, outcome.status)
        progress.record(result)
        _events.trySend(GameEvent.Finished(result))
    }

    private fun registerInput() {
        if (_state.value.assistActive) {
            _state.update { it.copy(assistActive = false) }
        }
        armAssist()
    }

    private fun armAssist() {
        assistJob?.cancel()
        val elapsed = System.currentTimeMillis() - enteredAt
        val remaining = GameConfig.IDLE_ASSIST_HARD_MS - elapsed
        val wait = minOf(GameConfig.IDLE_ASSIST_ARM_MS, maxOf(3000L, remaining))
        assistJob = viewModelScope.launch {
            delay(wait)
            _state.update { it.copy(assistActive = true) }
            while (isActive) {
                stepAssist()
                delay(GameConfig.IDLE_ASSIST_STEP_MS)
            }
        }
    }

    private fun stepAssist() {
        val current = board ?: return
        if (_state.value.phase != GamePhase.IDLE) return
        val plan = solveStage.plan(current)
        val target = plan.firstOrNull()
        if (target != null && current.pourable(target)) {
            applyPour(target)
        } else {
            resolveNow()
        }
    }

    private fun publish(phase: GamePhase) {
        val current = board ?: return
        val stage = current.stage
        val preview: TurnPreview? = if (_state.value.forecastOn) previewTurn(current) else null
        val order = ArrayList<Int>()
        val pondNodes = PrairieMap.ponds(stage)
        pondNodes.forEach { node ->
            order.add(node)
            if (stage.hasSeep && node == PrairieMap.POND_B) {
                order.add(PrairieMap.SEEP)
            }
        }
        val views = order.map { node ->
            val isSeep = node == PrairieMap.SEEP
            PondView(
                nodeId = node,
                name = if (isSeep) SampleData.seepName else SampleData.pondName(pondNodes.indexOf(node)),
                depth = current.depthOf(node),
                ghostDepth = preview?.depths?.get(node) ?: -1,
                animals = current.animalsAt(node),
                pourEnabled = phase == GamePhase.IDLE &&
                    (current.pourable(node) || _state.value.lureArmed),
                isSeep = isSeep,
                strained = node == strainedNode,
                moving = preview?.destinations?.containsKey(node) == true,
                lured = current.luredNode == node
            )
        }
        val sluices = PrairieMap.sluices(stage).mapIndexed { index, pair ->
            SluiceView(
                index = index,
                upperNode = pair.first,
                open = current.sluiceOpen.getOrElse(index) { false }
            )
        }
        _state.update { current2 ->
            current2.copy(
            loaded = true,
            stageIndex = stage.index,
            stageName = stage.name,
            tutorial = stage.pondCount == 2,
            turn = current.turn,
            turnLimit = stage.turnLimit,
            allowanceLeft = current.allowanceLeft,
            allowanceTotal = stage.allowance,
            strain = current.strain,
            herdSaved = current.herdSaved(),
            herdTotal = stage.animals,
            storm = current.stormThisTurn,
            forecastNumbers = options.forecastNumbers,
            depthBands = options.depthBands,
            luresLeft = current.luresLeft,
            phase = phase,
            ponds = views,
            sluices = sluices
            )
        }
    }
}
