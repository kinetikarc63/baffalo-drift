package com.niwpuku6.quzkit.core.di

import android.content.Context
import com.niwpuku6.quzkit.data.local.PrairiePreferences
import com.niwpuku6.quzkit.data.repository.ProgressRepositoryImpl
import com.niwpuku6.quzkit.data.repository.SettingsRepositoryImpl
import com.niwpuku6.quzkit.domain.repository.ProgressRepository
import com.niwpuku6.quzkit.domain.repository.SettingsRepository
import com.niwpuku6.quzkit.domain.usecase.EvaluateStageResultUseCase
import com.niwpuku6.quzkit.domain.usecase.GenerateStageUseCase
import com.niwpuku6.quzkit.domain.usecase.PreviewTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.ResolveTurnUseCase
import com.niwpuku6.quzkit.domain.usecase.SolveStageUseCase

object ServiceLocator {

    private var progress: ProgressRepository? = null
    private var settings: SettingsRepository? = null
    private var factory: AppViewModelFactory? = null

    fun init(context: Context) {
        if (factory != null) return
        val preferences = PrairiePreferences(context.applicationContext)
        val progressStore = ProgressRepositoryImpl(preferences)
        val settingsStore = SettingsRepositoryImpl(preferences)
        val resolveTurn = ResolveTurnUseCase()
        val solveStage = SolveStageUseCase(resolveTurn)
        progress = progressStore
        settings = settingsStore
        factory = AppViewModelFactory(
            progress = progressStore,
            settings = settingsStore,
            generateStage = GenerateStageUseCase(solveStage),
            solveStage = solveStage,
            resolveTurn = resolveTurn,
            previewTurn = PreviewTurnUseCase(resolveTurn),
            evaluateResult = EvaluateStageResultUseCase()
        )
    }

    fun viewModelFactory(): AppViewModelFactory =
        checkNotNull(factory) { "ServiceLocator must be initialised from MainActivity" }

    fun progressStore(): ProgressRepository =
        checkNotNull(progress) { "ServiceLocator must be initialised from MainActivity" }

    fun settingsStore(): SettingsRepository =
        checkNotNull(settings) { "ServiceLocator must be initialised from MainActivity" }
}
