package com.example.ui.theme

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Shapes
import androidx.compose.material3.darkColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.ui.unit.dp

private val DxrDarkColorScheme = darkColorScheme(
    primary = DxrCognacLeather,
    onPrimary = DxrObsidian,
    primaryContainer = DxrCognacMuted,
    onPrimaryContainer = DxrCognacHighlight,
    secondary = DxrClusterCyan,
    onSecondary = DxrObsidian,
    secondaryContainer = DxrClusterCyanContainer,
    onSecondaryContainer = DxrClusterCyan,
    tertiary = DxrAmberWarning,
    onTertiary = DxrObsidian,
    background = DxrObsidian,
    onBackground = DxrTextPrimary,
    surface = DxrCarbonSurface,
    onSurface = DxrTextPrimary,
    surfaceVariant = DxrSlateContainer,
    onSurfaceVariant = DxrTextSecondary,
    outline = DxrBrushedGunmetal,
    outlineVariant = DxrBrushedGunmetal,
    error = DxrRedlineCrimson,
    onError = DxrTextPrimary
)

val DxrShapes = Shapes(
    small = RoundedCornerShape(8.dp),
    medium = RoundedCornerShape(14.dp),
    large = RoundedCornerShape(20.dp)
)

@Composable
fun DxrCockpitTheme(
    content: @Composable () -> Unit
) {
    MaterialTheme(
        colorScheme = DxrDarkColorScheme,
        typography = DxrTypography,
        shapes = DxrShapes,
        content = content
    )
}
