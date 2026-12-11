package com.example.ui.screens

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.border
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.BoxWithConstraints
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.aspectRatio
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.offset
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Lightbulb
import androidx.compose.material.icons.filled.Palette
import androidx.compose.material.icons.filled.Visibility
import androidx.compose.material.icons.filled.VisibilityOff
import androidx.compose.material.icons.filled.Warning
import androidx.compose.material3.FilterChip
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.example.R
import com.example.data.CockpitCalloutZone
import com.example.ui.components.DxrSectionHeader
import com.example.ui.components.DxrSurfaceCard
import com.example.ui.theme.DxrAmberWarning
import com.example.ui.theme.DxrClusterCyan
import com.example.ui.theme.DxrCognacLeather
import com.example.ui.theme.DxrObsidian
import com.example.viewmodel.DxrConsoleUiState

@Composable
fun VisualReferenceTab(
    uiState: DxrConsoleUiState,
    onSelectCallout: (String) -> Unit,
    onTogglePins: () -> Unit,
    onSelectAmbient: (String) -> Unit,
    modifier: Modifier = Modifier
) {
    val activeAmbient = uiState.ambientPresets.firstOrNull {
        it.name == uiState.selectedAmbientName
    } ?: uiState.ambientPresets.first()

    LazyColumn(
        modifier = modifier
            .fillMaxSize()
            .testTag("visual_reference_tab_list"),
        contentPadding = PaddingValues(horizontal = 16.dp, vertical = 16.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {
        item {
            Row(
                modifier = Modifier.fillMaxWidth(),
                verticalAlignment = Alignment.CenterVertically,
                horizontalArrangement = Arrangement.SpaceBetween
            ) {
                DxrSectionHeader(
                    title = "Reference Image 2 Inspector",
                    subtitle = "Art direction guide ONLY — never used as a flat in-game backdrop",
                    modifier = Modifier.weight(1f)
                )
                IconButton(
                    onClick = onTogglePins,
                    modifier = Modifier.testTag("toggle_callout_pins_button")
                ) {
                    Icon(
                        imageVector = if (uiState.showCalloutPins) Icons.Filled.Visibility else Icons.Filled.VisibilityOff,
                        contentDescription = stringResource(R.string.cd_toggle_callouts),
                        tint = DxrClusterCyan
                    )
                }
            }
        }

        item {
            ReferenceImageCanvas(
                callouts = uiState.cockpitCallouts,
                selectedCalloutId = uiState.selectedCalloutId,
                showPins = uiState.showCalloutPins,
                onSelectCallout = onSelectCallout
            )
        }

        item {
            LazyRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                items(uiState.cockpitCallouts, key = { it.id }) { zone ->
                    val selected = zone.id == uiState.selectedCalloutId
                    FilterChip(
                        selected = selected,
                        onClick = { onSelectCallout(zone.id) },
                        label = {
                            Text(
                                text = "${zone.badge} · ${zone.title.substringBefore(" ")}",
                                style = MaterialTheme.typography.labelMedium
                            )
                        },
                        modifier = Modifier.testTag("callout_chip_${zone.id}")
                    )
                }
            }
        }

        uiState.activeCallout?.let { activeZone ->
            item {
                DxrSurfaceCard(borderColor = DxrCognacLeather.copy(alpha = 0.6f)) {
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.SpaceBetween,
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = "${activeZone.badge} · ${activeZone.title}",
                            style = MaterialTheme.typography.titleMedium,
                            color = DxrCognacLeather,
                            modifier = Modifier.weight(1f)
                        )
                        Surface(
                            shape = RoundedCornerShape(8.dp),
                            color = DxrClusterCyan.copy(alpha = 0.16f)
                        ) {
                            Text(
                                text = activeZone.targetPhase,
                                style = MaterialTheme.typography.labelSmall,
                                color = DxrClusterCyan,
                                modifier = Modifier.padding(horizontal = 8.dp, vertical = 4.dp)
                            )
                        }
                    }
                    Spacer(modifier = Modifier.height(8.dp))
                    Text(
                        text = activeZone.summary,
                        style = MaterialTheme.typography.bodyMedium,
                        color = MaterialTheme.colorScheme.onSurface
                    )
                }
            }
        }

        item {
            Surface(
                modifier = Modifier.fillMaxWidth(),
                shape = MaterialTheme.shapes.medium,
                color = DxrAmberWarning.copy(alpha = 0.10f),
                border = BorderStroke(1.dp, DxrAmberWarning.copy(alpha = 0.45f))
            ) {
                Row(
                    modifier = Modifier.padding(14.dp),
                    horizontalArrangement = Arrangement.spacedBy(12.dp),
                    verticalAlignment = Alignment.Top
                ) {
                    Icon(
                        imageVector = Icons.Filled.Warning,
                        contentDescription = null,
                        tint = DxrAmberWarning
                    )
                    Column(verticalArrangement = Arrangement.spacedBy(4.dp)) {
                        Text(
                            text = "Reference Image 1 Pending Upload",
                            style = MaterialTheme.typography.titleMedium,
                            color = DxrAmberWarning
                        )
                        Text(
                            text = "Only Reference Image 2 (DXR concept) was present in this turn's attachment payload. Place the original RHD cockpit photo at Documentation/References/ref_01_rhd_cockpit_photo.png before Phase 1 modeling.",
                            style = MaterialTheme.typography.bodyMedium,
                            color = MaterialTheme.colorScheme.onSurface
                        )
                    }
                }
            }
        }

        item {
            DxrSectionHeader(
                title = "Cabin Ambient Lighting Architecture",
                subtitle = "6 real URP interior lighting presets (no flat screen overlays)",
                icon = Icons.Filled.Lightbulb
            )
            Spacer(modifier = Modifier.height(10.dp))
            DxrSurfaceCard(borderColor = activeAmbient.color.copy(alpha = 0.65f)) {
                Text(
                    text = "ACTIVE PRESET SPEC · ${activeAmbient.name.uppercase()}",
                    style = MaterialTheme.typography.labelMedium,
                    color = activeAmbient.color
                )
                Spacer(modifier = Modifier.height(10.dp))
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween
                ) {
                    uiState.ambientPresets.forEach { preset ->
                        val isSelected = preset.name == uiState.selectedAmbientName
                        Column(
                            horizontalAlignment = Alignment.CenterHorizontally,
                            modifier = Modifier
                                .clip(RoundedCornerShape(10.dp))
                                .clickable { onSelectAmbient(preset.name) }
                                .padding(horizontal = 4.dp, vertical = 6.dp)
                                .testTag("ambient_preset_${preset.name.lowercase().replace(" ", "_")}")
                        ) {
                            Box(
                                modifier = Modifier
                                    .size(34.dp)
                                    .clip(CircleShape)
                                    .background(preset.color)
                                    .border(
                                        width = if (isSelected) 2.5.dp else 1.dp,
                                        color = if (isSelected) Color.White else Color.White.copy(alpha = 0.25f),
                                        shape = CircleShape
                                    )
                            )
                            Spacer(modifier = Modifier.height(4.dp))
                            Text(
                                text = preset.name.substringBefore(" "),
                                style = MaterialTheme.typography.labelSmall,
                                color = if (isSelected) MaterialTheme.colorScheme.onSurface else MaterialTheme.colorScheme.onSurfaceVariant
                            )
                        }
                    }
                }
            }
        }

        item {
            DxrSectionHeader(
                title = "URP PBR Material Targets",
                subtitle = "Interior material palette derived from visual references",
                icon = Icons.Filled.Palette
            )
        }

        items(uiState.pbrMaterials, key = { it.surface }) { mat ->
            DxrSurfaceCard {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Box(
                        modifier = Modifier
                            .size(36.dp)
                            .clip(RoundedCornerShape(8.dp))
                            .background(mat.swatchHex)
                            .border(1.dp, Color.White.copy(alpha = 0.2f), RoundedCornerShape(8.dp))
                    )
                    Spacer(modifier = Modifier.width(12.dp))
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = mat.surface,
                            style = MaterialTheme.typography.titleMedium,
                            color = MaterialTheme.colorScheme.onSurface
                        )
                        Text(
                            text = mat.finish,
                            style = MaterialTheme.typography.bodyMedium,
                            color = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                    }
                    Column(horizontalAlignment = Alignment.End) {
                        Text(
                            text = "MET ${mat.metallic}",
                            style = MaterialTheme.typography.labelSmall,
                            color = DxrClusterCyan
                        )
                        Text(
                            text = "SMT ${mat.smoothness}",
                            style = MaterialTheme.typography.labelSmall,
                            color = DxrCognacLeather
                        )
                    }
                }
            }
        }

        item { Spacer(modifier = Modifier.height(12.dp)) }
    }
}

@Composable
private fun ReferenceImageCanvas(
    callouts: List<CockpitCalloutZone>,
    selectedCalloutId: String,
    showPins: Boolean,
    onSelectCallout: (String) -> Unit
) {
    Surface(
        modifier = Modifier.fillMaxWidth(),
        shape = MaterialTheme.shapes.large,
        border = BorderStroke(1.dp, MaterialTheme.colorScheme.outline)
    ) {
        BoxWithConstraints(
            modifier = Modifier
                .fillMaxWidth()
                .aspectRatio(16f / 9f)
        ) {
            val containerWidth = maxWidth
            val containerHeight = maxHeight

            Image(
                painter = painterResource(id = R.drawable.ref_02_dxr_cockpit_concept),
                contentDescription = stringResource(R.string.cd_cockpit_reference),
                contentScale = ContentScale.Crop,
                modifier = Modifier.fillMaxSize()
            )

            if (showPins) {
                callouts.forEach { zone ->
                    val isSelected = zone.id == selectedCalloutId
                    val pinSize = 28.dp
                    val xOffset = (containerWidth * zone.xFraction) - (pinSize / 2)
                    val yOffset = (containerHeight * zone.yFraction) - (pinSize / 2)

                    Box(
                        modifier = Modifier
                            .offset(x = xOffset.coerceIn(4.dp, containerWidth - pinSize - 4.dp), y = yOffset.coerceIn(4.dp, containerHeight - pinSize - 4.dp))
                            .size(pinSize)
                            .clip(CircleShape)
                            .background(if (isSelected) DxrCognacLeather else DxrObsidian.copy(alpha = 0.85f))
                            .border(
                                width = if (isSelected) 2.dp else 1.dp,
                                color = if (isSelected) Color.White else DxrClusterCyan,
                                shape = CircleShape
                            )
                            .clickable { onSelectCallout(zone.id) }
                            .testTag("callout_pin_${zone.id}"),
                        contentAlignment = Alignment.Center
                    ) {
                        Text(
                            text = zone.badge,
                            style = MaterialTheme.typography.labelSmall,
                            color = if (isSelected) DxrObsidian else Color.White
                        )
                    }
                }
            }
        }
    }
}
