package com.example.data

import androidx.compose.ui.graphics.Color

enum class ConsoleTab {
    OVERVIEW,
    VISUALS,
    ARCHITECTURE,
    ROADMAP
}

enum class VerificationStatus(val label: String) {
    IMPLEMENTED("IMPLEMENTED"),
    CONFIGURED("CONFIGURED"),
    DOCUMENTED("DOCUMENTED"),
    NOT_YET_IMPLEMENTED("PHASE 1–6"),
    NOT_YET_TESTED("UNITY EDITOR REQ")
}

data class FoundationStatusItem(
    val id: String,
    val title: String,
    val detail: String,
    val artifactPath: String,
    val status: VerificationStatus
)

data class CockpitCalloutZone(
    val id: String,
    val badge: String,
    val title: String,
    val xFraction: Float,
    val yFraction: Float,
    val summary: String,
    val targetPhase: String
)

data class MaterialPbrSpec(
    val surface: String,
    val finish: String,
    val swatchHex: Color,
    val metallic: String,
    val smoothness: String
)

enum class ModuleDomain(val label: String) {
    ALL("All"),
    VEHICLE("Vehicle"),
    TRANSMISSION("Gearbox"),
    INFOTAINMENT("Infotainment"),
    ENVIRONMENT("World & Light"),
    CORE("Core & Input")
}

data class ArchitectureModuleSpec(
    val id: String,
    val name: String,
    val assembly: String,
    val domain: ModuleDomain,
    val contractPath: String,
    val responsibility: String,
    val keyCapabilities: List<String>,
    val status: VerificationStatus
)

data class AmbientLightSpec(
    val name: String,
    val color: Color
)

data class RoadmapPhaseSpec(
    val phaseNumber: Int,
    val title: String,
    val statusLabel: String,
    val isCurrent: Boolean,
    val deliverables: List<String>,
    val exitGate: String
)

data class UrpTierSpec(
    val tierName: String,
    val targetFps: String,
    val msaa: String,
    val renderScale: String,
    val shadowSpec: String,
    val mirrorSpec: String
)
