package com.example.viewmodel

import androidx.lifecycle.ViewModel
import com.example.data.AmbientLightSpec
import com.example.data.ArchitectureModuleSpec
import com.example.data.CockpitCalloutZone
import com.example.data.ConsoleTab
import com.example.data.DxrFoundationRepository
import com.example.data.FoundationStatusItem
import com.example.data.MaterialPbrSpec
import com.example.data.ModuleDomain
import com.example.data.RoadmapPhaseSpec
import com.example.data.UrpTierSpec
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.update

data class DxrConsoleUiState(
    val activeTab: ConsoleTab = ConsoleTab.OVERVIEW,
    val statusMatrix: List<FoundationStatusItem> = emptyList(),
    val cockpitCallouts: List<CockpitCalloutZone> = emptyList(),
    val selectedCalloutId: String = "infotainment",
    val showCalloutPins: Boolean = true,
    val pbrMaterials: List<MaterialPbrSpec> = emptyList(),
    val ambientPresets: List<AmbientLightSpec> = emptyList(),
    val selectedAmbientName: String = "Cyan",
    val selectedDomain: ModuleDomain = ModuleDomain.ALL,
    val modules: List<ArchitectureModuleSpec> = emptyList(),
    val expandedModuleIds: Set<String> = setOf("manual_gearbox"),
    val urpTiers: List<UrpTierSpec> = emptyList(),
    val roadmapPhases: List<RoadmapPhaseSpec> = emptyList()
) {
    val filteredModules: List<ArchitectureModuleSpec>
        get() = if (selectedDomain == ModuleDomain.ALL) {
            modules
        } else {
            modules.filter { it.domain == selectedDomain }
        }

    val activeCallout: CockpitCalloutZone?
        get() = cockpitCallouts.firstOrNull { it.id == selectedCalloutId } ?: cockpitCallouts.firstOrNull()
}

class DxrConsoleViewModel(
    repository: DxrFoundationRepository = DxrFoundationRepository()
) : ViewModel() {

    private val _uiState = MutableStateFlow(
        DxrConsoleUiState(
            statusMatrix = repository.statusMatrix,
            cockpitCallouts = repository.cockpitCallouts,
            pbrMaterials = repository.pbrMaterialSpecs,
            ambientPresets = repository.ambientPresets,
            modules = repository.architectureModules,
            urpTiers = repository.urpTiers,
            roadmapPhases = repository.roadmapPhases
        )
    )
    val uiState: StateFlow<DxrConsoleUiState> = _uiState.asStateFlow()

    fun selectTab(tab: ConsoleTab) {
        _uiState.update { it.copy(activeTab = tab) }
    }

    fun selectCallout(calloutId: String) {
        _uiState.update { it.copy(selectedCalloutId = calloutId, showCalloutPins = true) }
    }

    fun toggleCalloutPins() {
        _uiState.update { it.copy(showCalloutPins = !it.showCalloutPins) }
    }

    fun selectAmbientPreset(name: String) {
        _uiState.update { it.copy(selectedAmbientName = name) }
    }

    fun selectDomain(domain: ModuleDomain) {
        _uiState.update { it.copy(selectedDomain = domain) }
    }

    fun toggleModuleExpanded(moduleId: String) {
        _uiState.update { state ->
            val updated = if (moduleId in state.expandedModuleIds) {
                state.expandedModuleIds - moduleId
            } else {
                state.expandedModuleIds + moduleId
            }
            state.copy(expandedModuleIds = updated)
        }
    }
}
