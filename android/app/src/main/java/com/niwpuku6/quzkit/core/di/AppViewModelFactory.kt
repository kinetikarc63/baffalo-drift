package com.niwpuku6.quzkit.core.di

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import com.niwpuku6.quzkit.domain.repository.SettingsRepository
import com.niwpuku6.quzkit.domain.usecase.EvaluateStageResultUseCase
import com.niwpuku6.quzkit.domain.usecase.GenerateStageUseCase
import com.niwpuku6.quzkit.domain.usecase.PreviewTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.ResolveTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.SolveStageUseCase
import com.niwpuku6.quzkit.presentation.app.AppViewModel
import com.niwpuku6.quzkit.presentation.game.GameViewModel
import com.niwpuku6.quzkit.presentation.gameover.GameOverViewModel
import com.niwpuku6.quzkit.presentation.levels.LevelsViewModel
import com.niwpuku6.quzkit.presentation.menu.MenuViewModel
import com.niwpuku6.quzkit.presentation.settings.SettingsViewModel
import com.niwpuku6.quzkit.presentation.splash.SplashViewModel

class AppViewModelFactory(
    private val progress: ProgressRepository,
    private val settings: SettingsRepository,
    private val generateStage: GenerateStageUseCase,
    private val solveStage: SolveStageUseCase,
    private val resolveTurn: ResolveTurnUseCase,
    private val previewTurn: PreviewTurnUseCase,
    private val evaluateResult: EvaluateStageResultUseCase
) : ViewModelProvider.Factory {

    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        val created: ViewModel = when {
            modelClass.isAssignableFrom(AppViewModel::class.java) -> AppViewModel()
            modelClass.isAssignableFrom(SplashViewModel::class.java) -> SplashViewModel()
            modelClass.isAssignableFrom(MenuViewModel::class.java) -> MenuViewModel(progress)
            modelClass.isAssignableFrom(LevelsViewModel::class.java) -> LevelsViewModel(progress)
            modelClass.isAssignableFrom(SettingsViewModel::class.java) ->
                SettingsViewModel(settings, progress)
            modelClass.isAssignableFrom(GameOverViewModel::class.java) ->
                GameOverViewModel(progress)
            modelClass.isAssignableFrom(GameViewModel::class.java) -> GameViewModel(
                progress = progress,
                settings = settings,
                generateStage = generateStage,
                solveStage = solveStage,
                resolveTurn = resolveTurn,
                previewTurn = previewTurn,
                evaluateResult = evaluateResult
            )
            else -> throw IllegalArgumentException(modelClass.name)
        }
        @Suppress("UNCHECKED_CAST")
        return created as T
    }
}
