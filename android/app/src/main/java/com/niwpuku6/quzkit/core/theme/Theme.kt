package com.niwpuku6.quzkit.core.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable

private val PrairieColors = lightColorScheme(
    primary = Terracotta,
    onPrimary = InkOnDark,
    primaryContainer = TerracottaDeep,
    onPrimaryContainer = InkOnDark,
    secondary = PondWater,
    onSecondary = InkOnDark,
    secondaryContainer = PondDeep,
    onSecondaryContainer = InkOnDark,
    tertiary = Sage,
    onTertiary = InkPrimary,
    tertiaryContainer = SageSoft,
    onTertiaryContainer = InkPrimary,
    background = SandBackground,
    onBackground = InkPrimary,
    surface = SandSurface,
    onSurface = InkPrimary,
    surfaceVariant = SandSurfaceAlt,
    onSurfaceVariant = InkSecondary,
    outline = SandBorder,
    outlineVariant = EarthRim,
    error = WarningClay,
    onError = InkOnDark
)

@Composable
fun AppTheme(content: @Composable () -> Unit) {
    MaterialTheme(
        colorScheme = PrairieColors,
        typography = AppTypography,
        content = content
    )
}
