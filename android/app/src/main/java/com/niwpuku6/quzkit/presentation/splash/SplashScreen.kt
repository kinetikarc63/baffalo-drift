package com.niwpuku6.quzkit.presentation.splash

import androidx.compose.animation.core.LinearEasing
import androidx.compose.animation.core.RepeatMode
import androidx.compose.animation.core.animateFloat
import androidx.compose.animation.core.infiniteRepeatable
import androidx.compose.animation.core.rememberInfiniteTransition
import androidx.compose.animation.core.tween
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.offset
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.material3.LinearProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Shadow
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.lifecycle.viewmodel.compose.viewModel
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.core.di.AppViewModelFactory
import com.niwpuku6.quzkit.core.theme.InkMuted
import com.niwpuku6.quzkit.core.theme.InkOnDark
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import kotlin.math.sin

@Composable
fun SplashScreen(
    factory: AppViewModelFactory,
    onFinished: () -> Unit,
    modifier: Modifier = Modifier
) {
    val splashViewModel: SplashViewModel = viewModel(factory = factory)
    val finished by splashViewModel.finished.collectAsStateWithLifecycle()
    LaunchedEffect(finished) {
        if (finished) {
            onFinished()
        }
    }
    SplashContent(modifier = modifier)
}

@Composable
private fun SplashContent(modifier: Modifier = Modifier) {
    val loop = rememberInfiniteTransition(label = "splash")
    val float by loop.animateFloat(
        initialValue = -6f,
        targetValue = 6f,
        animationSpec = infiniteRepeatable(
            animation = tween(durationMillis = 4000, easing = LinearEasing),
            repeatMode = RepeatMode.Reverse
        ),
        label = "float"
    )
    val ring by loop.animateFloat(
        initialValue = 0f,
        targetValue = 1f,
        animationSpec = infiniteRepeatable(
            animation = tween(durationMillis = 2600, easing = LinearEasing),
            repeatMode = RepeatMode.Reverse
        ),
        label = "ring"
    )
    val motes by loop.animateFloat(
        initialValue = 0f,
        targetValue = 1f,
        animationSpec = infiniteRepeatable(
            animation = tween(durationMillis = 5500, easing = LinearEasing),
            repeatMode = RepeatMode.Restart
        ),
        label = "motes"
    )

    PrairieBackdrop(
        overlay = listOf(
            Color(0xF92A1C14),
            Color(0xF24A2E1F),
            Color(0xF78C4A2B)
        ),
        modifier = modifier
    ) {
        Canvas(modifier = Modifier.fillMaxSize()) {
            for (index in 0 until 14) {
                val baseX = ((index * 137) % 100) / 100f
                val drift = sin((motes + index * 0.17f) * 6.2831855f) * 0.02f
                val y = (1f - ((motes + index * 0.0714f) % 1f)) * size.height
                val radius = (1.2f + (index % 3)) * density
                drawCircle(
                    color = SandBorder.copy(alpha = 0.18f + (index % 4) * 0.04f),
                    radius = radius,
                    center = Offset((baseX + drift) * size.width, y)
                )
            }
        }
        Column(
            horizontalAlignment = Alignment.CenterHorizontally,
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
                .padding(horizontal = 28.dp),
            verticalArrangement = androidx.compose.foundation.layout.Arrangement.Center
        ) {
            Box(contentAlignment = Alignment.Center) {
                Canvas(modifier = Modifier.size(228.dp)) {
                    val radius = size.minDimension / 2f * (0.92f + ring * 0.05f)
                    drawCircle(
                        color = Terracotta.copy(alpha = 0.40f),
                        radius = radius,
                        style = Stroke(width = 1.5.dp.toPx())
                    )
                    drawCircle(
                        color = Terracotta.copy(alpha = 0.16f),
                        radius = radius * 0.78f,
                        style = Stroke(width = 1.dp.toPx())
                    )
                }
                Image(
                    painter = painterResource(R.drawable.logo),
                    contentDescription = null,
                    contentScale = ContentScale.Fit,
                    modifier = Modifier
                        .size(180.dp)
                        .offset(y = float.dp)
                )
            }
            Spacer(modifier = Modifier.height(34.dp))
            Text(
                text = stringResource(R.string.app_title),
                style = MaterialTheme.typography.displaySmall.copy(
                    shadow = Shadow(
                        color = Terracotta.copy(alpha = 0.60f),
                        offset = Offset(0f, 4f),
                        blurRadius = 18f
                    )
                ),
                color = InkOnDark,
                textAlign = TextAlign.Center
            )
            Spacer(modifier = Modifier.height(12.dp))
            Text(
                text = stringResource(R.string.splash_tagline),
                style = MaterialTheme.typography.labelSmall,
                color = SandBorder,
                textAlign = TextAlign.Center
            )
            Spacer(modifier = Modifier.height(28.dp))
            LinearProgressIndicator(
                color = Terracotta,
                trackColor = Color(0xFF3B2E24),
                modifier = Modifier
                    .width(180.dp)
                    .height(4.dp)
            )
            Spacer(modifier = Modifier.height(14.dp))
            Text(
                text = stringResource(R.string.splash_loading),
                style = MaterialTheme.typography.labelSmall,
                color = InkMuted,
                textAlign = TextAlign.Center
            )
            Spacer(modifier = Modifier.height(10.dp))
            Box(
                modifier = Modifier
                    .fillMaxWidth()
                    .height(1.dp)
            )
        }
    }
}
