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
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.CheckCircle
import androidx.compose.material.icons.filled.DirectionsCar
import androidx.compose.material.icons.filled.Memory
import androidx.compose.material.icons.filled.VerifiedUser
import androidx.compose.material3.Button
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Brush
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.example.R
import com.example.data.ConsoleTab
import com.example.ui.components.DxrSectionHeader
import com.example.ui.components.DxrSurfaceCard
import com.example.ui.components.PhaseBoundaryBanner
import com.example.ui.components.SpecBadge
import com.example.ui.components.StatusPill
import com.example.ui.theme.DxrCarbonSurface
import com.example.ui.theme.DxrClusterCyan
import com.example.ui.theme.DxrCognacLeather
import com.example.ui.theme.DxrObsidian
import com.example.viewmodel.DxrConsoleUiState

@Composable
fun OverviewTab(
    uiState: DxrConsoleUiState,
    onNavigateTab: (ConsoleTab) -> Unit,
    modifier: Modifier = Modifier
) {
    LazyColumn(
        modifier = modifier
            .fillMaxSize()
            .testTag("overview_tab_list"),
        contentPadding = PaddingValues(horizontal = 16.dp, vertical = 16.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {
        item {
            HeroIdentityBanner(onNavigateTab = onNavigateTab)
        }

        item {
            PhaseBoundaryBanner()
        }

        item {
            DxrSectionHeader(
                title = "Verified Target Stack",
                subtitle = "Unity 6 LTS + URP 17 mobile rendering pipeline",
                icon = Icons.Filled.Memory
            )
            Spacer(modifier = Modifier.height(10.dp))
            Column(verticalArrangement = Arrangement.spacedBy(8.dp)) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    SpecBadge("Engine", "Unity 6 LTS (6000.0)", DxrCognacLeather, Modifier.weight(1f))
                    SpecBadge("Render Pipeline", "URP 17 (Vulkan)", DxrClusterCyan, Modifier.weight(1f))
                }
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    SpecBadge("Android NDK", "r27c · IL2CPP ARM64", DxrClusterCyan, Modifier.weight(1f))
                    SpecBadge("Cockpit Layout", "RHD · 5-Spd Manual", DxrCognacLeather, Modifier.weight(1f))
                }
            }
        }

        item {
            DxrSectionHeader(
                title = "Phase 0 Verification Matrix",
                subtitle = "Honest separation of implemented, configured, documented & pending items",
                icon = Icons.Filled.VerifiedUser
            )
        }

        items(uiState.statusMatrix, key = { it.id }) { item ->
            DxrSurfaceCard(modifier = Modifier.testTag("status_card_${item.id}")) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.Top
                ) {
                    Text(
                        text = item.title,
                        style = MaterialTheme.typography.titleMedium,
                        color = MaterialTheme.colorScheme.onSurface,
                        modifier = Modifier
                            .weight(1f)
                            .padding(end = 8.dp)
                    )
                    StatusPill(status = item.status)
                }
                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = item.detail,
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = item.artifactPath,
                    style = MaterialTheme.typography.labelMedium,
                    color = DxrClusterCyan
                )
            }
        }

        item {
            Spacer(modifier = Modifier.height(12.dp))
        }
    }
}

@Composable
private fun HeroIdentityBanner(
    onNavigateTab: (ConsoleTab) -> Unit
) {
    Box(
        modifier = Modifier
            .fillMaxWidth()
            .clip(MaterialTheme.shapes.large)
            .background(
                Brush.linearGradient(
                    colors = listOf(
                        DxrCarbonSurface,
                        ColorMixObsidianCognac(),
                        DxrObsidian
                    )
                )
            )
            .padding(20.dp)
    ) {
        Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
            Row(
                verticalAlignment = Alignment.CenterVertically,
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                Icon(
                    imageVector = Icons.Filled.DirectionsCar,
                    contentDescription = null,
                    tint = DxrCognacLeather
                )
                Text(
                    text = stringResource(R.string.phase_zero_badge),
                    style = MaterialTheme.typography.labelMedium,
                    color = DxrCognacLeather
                )
            }

            Text(
                text = "DXR Cockpit Simulator",
                style = MaterialTheme.typography.displaySmall,
                color = MaterialTheme.colorScheme.onBackground
            )

            Text(
                text = "DXR Studios · First-person 3D right-hand-drive driving simulator foundation with manual H-pattern transmission and DXR Smart Infotainment.",
                style = MaterialTheme.typography.bodyMedium,
                color = MaterialTheme.colorScheme.onSurfaceVariant
            )

            Row(
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(top = 6.dp),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Button(
                    onClick = { onNavigateTab(ConsoleTab.VISUALS) },
                    modifier = Modifier
                        .weight(1f)
                        .testTag("cta_inspect_visuals"),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = DxrCognacLeather,
                        contentColor = DxrObsidian
                    ),
                    shape = RoundedCornerShape(12.dp)
                ) {
                    Text(
                        text = "Inspect Visual Ref",
                        style = MaterialTheme.typography.labelLarge
                    )
                }

                OutlinedButton(
                    onClick = { onNavigateTab(ConsoleTab.ARCHITECTURE) },
                    modifier = Modifier
                        .weight(1f)
                        .testTag("cta_explore_modules"),
                    shape = RoundedCornerShape(12.dp)
                ) {
                    Icon(
                        imageVector = Icons.Filled.CheckCircle,
                        contentDescription = null,
                        tint = DxrClusterCyan,
                        modifier = Modifier.padding(end = 6.dp)
                    )
                    Text(
                        text = "C# Modules",
                        style = MaterialTheme.typography.labelLarge,
                        color = MaterialTheme.colorScheme.onSurface
                    )
                }
            }
        }
    }
}

@Composable
private fun ColorMixObsidianCognac() = DxrCognacLeather.copy(alpha = 0.22f)
