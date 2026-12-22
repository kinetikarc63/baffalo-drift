package com.niwpuku6.quzkit.presentation.rules

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.Canvas
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.CornerRadius
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.PathEffect
import androidx.compose.ui.graphics.StrokeCap
import androidx.compose.ui.graphics.drawscope.DrawScope
import androidx.compose.ui.graphics.drawscope.Stroke
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.niwpuku6.quzkit.R
import com.niwpuku6.quzkit.data.sample.SampleData
import com.niwpuku6.quzkit.core.theme.EarthHollow
import com.niwpuku6.quzkit.core.theme.EarthRim
import com.niwpuku6.quzkit.core.theme.InkPrimary
import com.niwpuku6.quzkit.core.theme.InkSecondary
import com.niwpuku6.quzkit.core.theme.PondShine
import com.niwpuku6.quzkit.core.theme.PondWater
import com.niwpuku6.quzkit.core.theme.Sage
import com.niwpuku6.quzkit.core.theme.SandBorder
import com.niwpuku6.quzkit.core.theme.SandSurface
import com.niwpuku6.quzkit.core.theme.Terracotta
import com.niwpuku6.quzkit.core.theme.WarningClay
import com.niwpuku6.quzkit.core.ui.PrairieBackdrop
import com.niwpuku6.quzkit.core.ui.ScreenHeader
import com.niwpuku6.quzkit.core.ui.SectionLabel
import com.niwpuku6.quzkit.core.ui.TrailOutlineButton

private data class RuleCard(val titleRes: Int, val bodyRes: Int, val kind: Int)

private val ruleCards = listOf(
    RuleCard(R.string.rule_title_1, R.string.rule_body_1, 0),
    RuleCard(R.string.rule_title_2, R.string.rule_body_2, 1),
    RuleCard(R.string.rule_title_3, R.string.rule_body_3, 2),
    RuleCard(R.string.rule_title_4, R.string.rule_body_4, 3)
)

@Composable
fun RulesPanel(
    onMenu: () -> Unit,
    modifier: Modifier = Modifier
) {
    PrairieBackdrop(
        overlay = listOf(
            Color(0x66FAF5EC),
            Color(0xE6F2EAD8),
            Color(0xF5E8DDC4)
        ),
        modifier = modifier
    ) {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .safeDrawingPadding()
        ) {
            ScreenHeader(
                title = stringResource(R.string.label_rules),
                subtitle = null,
                onHome = onMenu
            )
            Column(
                modifier = Modifier
                    .weight(1f)
                    .fillMaxWidth()
                    .verticalScroll(rememberScrollState())
                    .padding(horizontal = 18.dp, vertical = 14.dp)
            ) {
                ruleCards.forEachIndexed { index, card ->
                    RuleRow(
                        index = index + 1,
                        titleRes = card.titleRes,
                        bodyRes = card.bodyRes,
                        kind = card.kind
                    )
                    Spacer(modifier = Modifier.height(12.dp))
                }
                GateCard()
                Spacer(modifier = Modifier.height(16.dp))
                TrailNotes()
                Spacer(modifier = Modifier.height(10.dp))
            }
            TrailOutlineButton(
                text = stringResource(R.string.cta_menu),
                onClick = onMenu,
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(horizontal = 24.dp)
            )
            Spacer(modifier = Modifier.height(22.dp))
        }
    }
}

@Composable
private fun RuleRow(index: Int, titleRes: Int, bodyRes: Int, kind: Int) {
    Surface(
        shape = RoundedCornerShape(16.dp),
        color = SandSurface.copy(alpha = 0.95f),
        border = BorderStroke(1.dp, SandBorder),
        shadowElevation = 6.dp,
        modifier = Modifier.fillMaxWidth()
    ) {
        Row(
            verticalAlignment = Alignment.Top,
            modifier = Modifier
                .fillMaxWidth()
                .padding(14.dp)
        ) {
            Canvas(modifier = Modifier.size(72.dp)) {
                drawRuleDiagram(kind)
            }
            Spacer(modifier = Modifier.width(14.dp))
            Column(modifier = Modifier.weight(1f)) {
                SectionLabel(text = stringResource(R.string.value_rule_index, index))
                Spacer(modifier = Modifier.height(4.dp))
                Text(
                    text = stringResource(titleRes),
                    style = MaterialTheme.typography.titleMedium,
                    color = InkPrimary
                )
                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = stringResource(bodyRes),
                    style = MaterialTheme.typography.bodyMedium,
                    color = InkSecondary
                )
            }
        }
    }
}

@Composable
private fun GateCard() {
    Surface(
        shape = RoundedCornerShape(16.dp),
        color = SandSurface.copy(alpha = 0.95f),
        border = BorderStroke(1.dp, Sage),
        shadowElevation = 6.dp,
        modifier = Modifier.fillMaxWidth()
    ) {
        Row(
            verticalAlignment = Alignment.Top,
            modifier = Modifier
                .fillMaxWidth()
                .padding(14.dp)
        ) {
            Image(
                painter = painterResource(R.drawable.sprite_3),
                contentDescription = stringResource(R.string.cd_sluice),
                contentScale = ContentScale.Fit,
                modifier = Modifier.size(72.dp)
            )
            Spacer(modifier = Modifier.width(14.dp))
            Column(modifier = Modifier.weight(1f)) {
                SectionLabel(text = stringResource(R.string.value_rule_index, 5))
                Spacer(modifier = Modifier.height(4.dp))
                Text(
                    text = stringResource(R.string.rule_title_5),
                    style = MaterialTheme.typography.titleMedium,
                    color = InkPrimary
                )
                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = stringResource(R.string.rule_body_5),
                    style = MaterialTheme.typography.bodyMedium,
                    color = InkSecondary
                )
            }
        }
    }
}

private fun DrawScope.drawRuleDiagram(kind: Int) {
    val radius = CornerRadius(6f, 6f)
    when (kind) {
        0 -> {
            drawRoundRect(
                color = EarthRim,
                topLeft = Offset(size.width * 0.12f, size.height * 0.52f),
                size = Size(size.width * 0.76f, size.height * 0.36f),
                cornerRadius = radius
            )
            drawRoundRect(
                color = PondWater,
                topLeft = Offset(size.width * 0.18f, size.height * 0.68f),
                size = Size(size.width * 0.64f, size.height * 0.16f),
                cornerRadius = radius
            )
            drawCircle(
                color = PondShine,
                radius = size.width * 0.09f,
                center = Offset(size.width * 0.5f, size.height * 0.26f)
            )
        }
        1 -> {
            drawRoundRect(
                color = EarthHollow,
                topLeft = Offset(size.width * 0.08f, size.height * 0.14f),
                size = Size(size.width * 0.38f, size.height * 0.3f),
                cornerRadius = radius
            )
            drawRoundRect(
                color = PondWater,
                topLeft = Offset(size.width * 0.1f, size.height * 0.2f),
                size = Size(size.width * 0.34f, size.height * 0.22f),
                cornerRadius = radius
            )
            drawRoundRect(
                color = EarthHollow,
                topLeft = Offset(size.width * 0.54f, size.height * 0.56f),
                size = Size(size.width * 0.38f, size.height * 0.3f),
                cornerRadius = radius
            )
            drawRoundRect(
                color = PondWater.copy(alpha = 0.6f),
                topLeft = Offset(size.width * 0.56f, size.height * 0.74f),
                size = Size(size.width * 0.34f, size.height * 0.1f),
                cornerRadius = radius
            )
            drawLine(
                color = Sage,
                start = Offset(size.width * 0.44f, size.height * 0.42f),
                end = Offset(size.width * 0.58f, size.height * 0.6f),
                strokeWidth = 4f,
                cap = StrokeCap.Round,
                pathEffect = PathEffect.dashPathEffect(floatArrayOf(6f, 5f))
            )
        }
        2 -> {
            drawRoundRect(
                color = EarthRim,
                topLeft = Offset(size.width * 0.14f, size.height * 0.56f),
                size = Size(size.width * 0.72f, size.height * 0.32f),
                cornerRadius = radius
            )
            drawRoundRect(
                color = PondWater.copy(alpha = 0.7f),
                topLeft = Offset(size.width * 0.2f, size.height * 0.76f),
                size = Size(size.width * 0.6f, size.height * 0.08f),
                cornerRadius = radius
            )
            for (index in 0 until 3) {
                val x = size.width * (0.28f + index * 0.22f)
                drawLine(
                    color = WarningClay.copy(alpha = 0.8f),
                    start = Offset(x, size.height * 0.48f),
                    end = Offset(x + size.width * 0.05f, size.height * 0.16f),
                    strokeWidth = 3f,
                    cap = StrokeCap.Round
                )
            }
        }
        else -> {
            drawCircle(
                color = PondWater,
                radius = size.width * 0.16f,
                center = Offset(size.width * 0.28f, size.height * 0.3f)
            )
            drawCircle(
                color = PondWater.copy(alpha = 0.45f),
                radius = size.width * 0.12f,
                center = Offset(size.width * 0.74f, size.height * 0.44f)
            )
            drawCircle(
                color = Terracotta,
                radius = size.width * 0.1f,
                center = Offset(size.width * 0.44f, size.height * 0.78f),
                style = Stroke(width = 3f)
            )
            drawLine(
                color = Sage,
                start = Offset(size.width * 0.42f, size.height * 0.68f),
                end = Offset(size.width * 0.3f, size.height * 0.44f),
                strokeWidth = 4f,
                cap = StrokeCap.Round
            )
        }
    }
}

@Composable
private fun TrailNotes() {
    Surface(
        shape = RoundedCornerShape(16.dp),
        color = SandSurface.copy(alpha = 0.9f),
        border = BorderStroke(1.dp, SandBorder),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp)
        ) {
            SectionLabel(text = stringResource(R.string.label_trail_notes))
            Spacer(modifier = Modifier.height(8.dp))
            SampleData.trailNotes.forEach { note ->
                Row(verticalAlignment = Alignment.Top) {
                    Canvas(modifier = Modifier.size(14.dp)) {
                        drawCircle(
                            color = Terracotta,
                            radius = size.minDimension * 0.22f,
                            center = Offset(size.width * 0.5f, size.height * 0.6f)
                        )
                    }
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(
                        text = note,
                        style = MaterialTheme.typography.bodyMedium,
                        color = InkSecondary,
                        modifier = Modifier.weight(1f)
                    )
                }
                Spacer(modifier = Modifier.height(6.dp))
            }
        }
    }
}
