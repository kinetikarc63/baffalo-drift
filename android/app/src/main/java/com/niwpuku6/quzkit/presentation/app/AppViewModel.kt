package com.niwpuku6.quzkit.presentation.app

import androidx.lifecycle.ViewModel
import com.niwpuku6.quzkit.core.navigation.Screen
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

class AppViewModel : ViewModel() {

    private val _screen = MutableStateFlow<Screen>(Screen.Splash)
    val screen: StateFlow<Screen> = _screen.asStateFlow()

    private val backStack = ArrayList<Screen>()
    private var gameToken = 0

    fun nextGameToken(): Int {
        gameToken += 1
        return gameToken
    }

    fun push(target: Screen) {
        val current = _screen.value
        if (current !is Screen.Splash) {
            backStack.add(current)
        }
        _screen.value = target
    }

    fun replaceTop(target: Screen) {
        _screen.value = target
    }

    fun toMenu() {
        backStack.clear()
        _screen.value = Screen.Menu
    }

    fun back(): Boolean {
        val previous = backStack.removeLastOrNull() ?: return false
        _screen.value = previous
        return true
    }
}
