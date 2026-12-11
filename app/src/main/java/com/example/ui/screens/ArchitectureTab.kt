package com.example.ui.screens

import androidx.compose.animation.AnimatedVisibility
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.AccountTree
import androidx.compose.material.icons.filled.ExpandLess
import androidx.compose.material.icons.filled.ExpandMore
import androidx.compose.material3.FilterChip
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.unit.dp
import com.example.R
import com.example.data.ModuleDomain
import com.example.ui.components.DxrSectionHeader
import com.example.ui.components.DxrSurfaceCard
import com.example.ui.components.StatusPill
import com.example.ui.theme.DxrClusterCyan
import com.example.ui.theme.DxrCognacLeather
import com.example.viewmodel.DxrConsoleUiState

@Composable
fun ArchitectureTab(
    uiState: DxrConsoleUiState,
    onSelectDomain: (ModuleDomain) -> Unit,
    onToggleExpand: (String) -> Unit,
    modifier: Modifier = Modifier
) {
    LazyColumn(
        modifier = modifier
            .fillMaxSize()
            .testTag("architecture_tab_list"),
        contentPadding = PaddingValues(horizontal = 16.dp, vertical = 16.dp),
        verticalArrangement = Arrangement.spacedBy(12.dp)
    ) {
        item {
            DxrSectionHeader(
                title = "Unity C# Modular Architecture",
                subtitle = "6 acyclic .asmdef assemblies & 13 independent vehicle/cabin subsystems",
                icon = Icons.Filled.AccountTree
            )
        }

        item {
            LazyRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                items(ModuleDomain.entries) { domain ->
                    FilterChip(
                        selected = uiState.selectedDomain == domain,
                        onClick = { onSelectDomain(domain) },
                        label = {
                            Text(
                                text = domain.label,
                                style = MaterialTheme.typography.labelMedium
                            )
                        },
                        modifier = Modifier.testTag("domain_filter_${domain.name.lowercase()}")
                    )
                }
            }
        }

        items(uiState.filteredModules, key = { it.id }) { mod ->
            val isExpanded = mod.id in uiState.expandedModuleIds
            DxrSurfaceCard(
                modifier = Modifier
                    .clickable { onToggleExpand(mod.id) }
                    .testTag("module_card_${mod.id}")
            ) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.SpaceBetween
                ) {
                    Column(modifier = Modifier.weight(1f)) {
                        Text(
                            text = mod.assembly,
                            style = MaterialTheme.typography.labelSmall,
                            color = DxrCognacLeather
                        )
                        Text(
                            text = mod.name,
                            style = MaterialTheme.typography.titleMedium,
                            color = MaterialTheme.colorScheme.onSurface
                        )
                    }
                    Row(
                        verticalAlignment = Alignment.CenterVertically,
                        horizontalArrangement = Arrangement.spacedBy(6.dp)
                    ) {
                        StatusPill(status = mod.status)
                        Icon(
                            imageVector = if (isExpanded) Icons.Filled.ExpandLess else Icons.Filled.ExpandMore,
                            contentDescription = stringResource(R.string.cd_expand_module),
                            tint = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                    }
                }

                Spacer(modifier = Modifier.height(6.dp))
                Text(
                    text = mod.responsibility,
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )

                AnimatedVisibility(visible = isExpanded) {
                    Column(
                        modifier = Modifier.padding(top = 10.dp),
                        verticalArrangement = Arrangement.spacedBy(6.dp)
                    ) {
                        HorizontalDivider(color = MaterialTheme.colorScheme.outline.copy(alpha = 0.4f))
                        Text(
                            text = "Contract: UnityProject/Assets/DXR/${mod.contractPath}",
                            style = MaterialTheme.typography.labelSmall,
                            color = DxrClusterCyan
                        )
                        mod.keyCapabilities.forEach { capability ->
                            Text(
                                text = "• $capability",
                                style = MaterialTheme.typography.bodyMedium,
                                color = MaterialTheme.colorScheme.onSurface
                            )
                        }
                    }
                }
            }
        }

        item { Spacer(modifier = Modifier.height(12.dp)) }
    }
}
