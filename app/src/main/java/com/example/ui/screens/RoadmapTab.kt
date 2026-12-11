package com.example.ui.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Flag
import androidx.compose.material.icons.filled.Tune
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.unit.dp
import com.example.ui.components.DxrSectionHeader
import com.example.ui.components.DxrSurfaceCard
import com.example.ui.theme.DxrClusterCyan
import com.example.ui.theme.DxrCognacLeather
import com.example.ui.theme.DxrObsidian
import com.example.viewmodel.DxrConsoleUiState

@Composable
fun RoadmapTab(
    uiState: DxrConsoleUiState,
    modifier: Modifier = Modifier
) {
    LazyColumn(
        modifier = modifier
            .fillMaxSize()
            .testTag("roadmap_tab_list"),
        contentPadding = PaddingValues(horizontal = 16.dp, vertical = 16.dp),
        verticalArrangement = Arrangement.spacedBy(14.dp)
    ) {
        item {
            DxrSectionHeader(
                title = "Phased Development Roadmap",
                subtitle = "Strict phase gating from Foundation (Phase 0) to Release APK (Phase 6)",
                icon = Icons.Filled.Flag
            )
        }

        items(uiState.roadmapPhases, key = { it.phaseNumber }) { phase ->
            DxrSurfaceCard(
                borderColor = if (phase.isCurrent) DxrCognacLeather else MaterialTheme.colorScheme.outline.copy(alpha = 0.6f),
                modifier = Modifier.testTag("roadmap_phase_${phase.phaseNumber}")
            ) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    Box(
                        modifier = Modifier
                            .size(34.dp)
                            .clip(CircleShape)
                            .background(if (phase.isCurrent) DxrCognacLeather else MaterialTheme.colorScheme.surfaceVariant),
                        contentAlignment = Alignment.Center
                    ) {
                        Text(
                            text = "P${phase.phaseNumber}",
                            style = MaterialTheme.typography.labelLarge,
                            color = if (phase.isCurrent) DxrObsidian else MaterialTheme.colorScheme.onSurface
                        )
                    }

                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = phase.title,
                            style = MaterialTheme.typography.titleMedium,
                            color = MaterialTheme.colorScheme.onSurface
                        )
                        Text(
                            text = phase.statusLabel,
                            style = MaterialTheme.typography.labelSmall,
                            color = if (phase.isCurrent) DxrCognacLeather else DxrClusterCyan
                        )
                    }
                }

                Spacer(modifier = Modifier.height(10.dp))
                phase.deliverables.forEach { item ->
                    Text(
                        text = "• $item",
                        style = MaterialTheme.typography.bodyMedium,
                        color = MaterialTheme.colorScheme.onSurfaceVariant,
                        modifier = Modifier.padding(bottom = 3.dp)
                    )
                }

                Spacer(modifier = Modifier.height(8.dp))
                HorizontalDivider(color = MaterialTheme.colorScheme.outline.copy(alpha = 0.4f))
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = "EXIT GATE: ${phase.exitGate}",
                    style = MaterialTheme.typography.labelMedium,
                    color = MaterialTheme.colorScheme.onSurface
                )
            }
        }

        item {
            DxrSectionHeader(
                title = "URP 17 Mobile Quality Matrix",
                subtitle = "Configured in Assets/DXR/Settings/DXR_Android_URP_Profile.json",
                icon = Icons.Filled.Tune
            )
        }

        items(uiState.urpTiers, key = { it.tierName }) { tier ->
            DxrSurfaceCard {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text(
                        text = tier.tierName,
                        style = MaterialTheme.typography.titleMedium,
                        color = MaterialTheme.colorScheme.onSurface
                    )
                    Surface(
                        shape = RoundedCornerShape(8.dp),
                        color = DxrClusterCyan.copy(alpha = 0.16f)
                    ) {
                        Text(
                            text = tier.targetFps,
                            style = MaterialTheme.typography.labelMedium,
                            color = DxrClusterCyan,
                            modifier = Modifier.padding(horizontal = 8.dp, vertical = 4.dp)
                        )
                    }
                }
                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = "MSAA: ${tier.msaa}  ·  Scale: ${tier.renderScale}",
                    style = MaterialTheme.typography.labelMedium,
                    color = DxrCognacLeather
                )
                Text(
                    text = "Shadows: ${tier.shadowSpec}",
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
                Text(
                    text = "Mirrors: ${tier.mirrorSpec}",
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
            }
        }

        item { Spacer(modifier = Modifier.height(12.dp)) }
    }
}
