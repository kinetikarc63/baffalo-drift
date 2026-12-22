package com.niwpuku6.quzkit.presentation.app

import androidx.activity.compose.BackHandler
import androidx.compose.animation.AnimatedContent
import androidx.compose.animation.core.tween
import androidx.compose.animation.fadeIn
import androidx.compose.animation.fadeOut
import androidx.compose.animation.slideInHorizontally
import androidx.compose.animation.slideOutHorizontally
import androidx.compose.animation.togetherWith
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.core.di.ServiceLocator
import com.niwpuku6.quzkit.core.navigation.Screen
import com.niwpuku6.quzkit.core.theme.SandBackground
import com.niwpuku6.quzkit.presentation.game.GameScreen
import com.niwpuku6.quzkit.presentation.gameover.GameOverScreen
import com.niwpuku6.quzkit.presentation.levels.LevelSelectPanel
import com.niwpuku6.quzkit.presentation.menu.MenuScreen
import com.niwpuku6.quzkit.presentation.rules.RulesPanel
import com.niwpuku6.quzkit.presentation.settings.SettingsPanel
import com.niwpuku6.quzkit.presentation.splash.SplashScreen

@Composable
fun AppRoot() {
    val factory = remember { ServiceLocator.viewModelFactory() }
    val appViewModel: AppViewModel = viewModel(factory = factory)
    val screen by appViewModel.screen.collectAsStateWithLifecycle()

    BackHandler(enabled = screen !is Screen.Splash && screen !is Screen.Menu) {
        if (!appViewModel.back()) {
            appViewModel.toMenu()
        }
    }

    Box(
        modifier = Modifier
            .fillMaxSize()
            .background(SandBackground)
    ) {
        AnimatedContent(
            targetState = screen,
            transitionSpec = {
                if (targetState is Screen.Game) {
                    (slideInHorizontally { full -> full / 4 } + fadeIn(tween(320)))
                        .togetherWith(
                            slideOutHorizontally { full -> -full / 6 } + fadeOut(tween(240))
                        )
                } else {
                    fadeIn(tween(400)).togetherWith(fadeOut(tween(300)))
                }
            },
            label = "destination"
        ) { target ->
            when (target) {
                is Screen.Splash -> SplashScreen(
                    factory = factory,
                    onFinished = { appViewModel.toMenu() }
                )

                is Screen.Menu -> MenuScreen(
                    factory = factory,
                    onPlay = { stage ->
                        appViewModel.push(Screen.Game(stage, appViewModel.nextGameToken()))
                    },
                    onLevels = { appViewModel.push(Screen.Levels) },
                    onRules = { appViewModel.push(Screen.Rules) },
                    onSettings = { appViewModel.push(Screen.Settings) }
                )

                is Screen.Game -> GameScreen(
                    factory = factory,
                    stageIndex = target.stageIndex,
                    token = target.token,
                    onLeave = { appViewModel.toMenu() },
                    onFinished = { result ->
                        appViewModel.replaceTop(
                            Screen.GameOver(
                                stageIndex = result.stageIndex,
                                outcomeId = result.status.ordinal,
                                stars = result.stars,
                                waterLeft = result.waterLeft,
                                turnsUsed = result.turnsUsed,
                                herdSaved = result.herdSaved,
                                herdTotal = result.herdTotal
                            )
                        )
                    }
                )

                is Screen.GameOver -> GameOverScreen(
                    factory = factory,
                    outcome = target,
                    onPlayAgain = {
                        appViewModel.replaceTop(
                            Screen.Game(target.stageIndex, appViewModel.nextGameToken())
                        )
                    },
                    onNextStage = {
                        appViewModel.replaceTop(
                            Screen.Game(target.stageIndex + 1, appViewModel.nextGameToken())
                        )
                    },
                    onMenu = { appViewModel.toMenu() }
                )

                is Screen.Levels -> LevelSelectPanel(
                    factory = factory,
                    onStage = { stage ->
                        appViewModel.push(Screen.Game(stage, appViewModel.nextGameToken()))
                    },
                    onMenu = { appViewModel.toMenu() }
                )

                is Screen.Rules -> RulesPanel(
                    onMenu = { appViewModel.toMenu() }
                )

                is Screen.Settings -> SettingsPanel(
                    factory = factory,
                    onMenu = { appViewModel.toMenu() }
                )
            }
        }
    }
}
