package com.example.data

import com.example.ui.theme.AmbientBlue
import com.example.ui.theme.AmbientCyan
import com.example.ui.theme.AmbientPurple
import com.example.ui.theme.AmbientRed
import com.example.ui.theme.AmbientWarmAmber
import com.example.ui.theme.AmbientWhite
import androidx.compose.ui.graphics.Color

class DxrFoundationRepository {

    val statusMatrix: List<FoundationStatusItem> = listOf(
        FoundationStatusItem(
            id = "docs_suite",
            title = "Phase 0 Master Documentation Suite",
            detail = "ARCHITECTURE, VISUAL_REFERENCE_GUIDE, DEVELOPMENT_ROADMAP, ASSET_LICENSES, BUILD_GUIDE, TESTING_STRATEGY",
            artifactPath = "Documentation/*.md",
            status = VerificationStatus.DOCUMENTED
        ),
        FoundationStatusItem(
            id = "unity_scaffold",
            title = "Unity 6 LTS + URP 17 Scaffold & .asmdef Graph",
            detail = "6 acyclic Unity assemblies, ProjectVersion 6000.0.48f1, URP 17.0.4 manifest, C# subsystem interfaces & DxrLogger",
            artifactPath = "UnityProject/Assets/DXR/",
            status = VerificationStatus.CONFIGURED
        ),
        FoundationStatusItem(
            id = "visual_ref_2",
            title = "Reference Image 2 Preserved & Analyzed",
            detail = "DXR RHD cockpit concept preserved in Documentation/References/ with full PBR & ergonomic breakdown",
            artifactPath = "Documentation/References/ref_02_dxr_cockpit_concept.png",
            status = VerificationStatus.IMPLEMENTED
        ),
        FoundationStatusItem(
            id = "visual_ref_1",
            title = "Reference Image 1 Upload Pending",
            detail = "Not included in prompt attachment payload; brief specs documented & awaiting manual file placement",
            artifactPath = "Documentation/References/ref_01_rhd_cockpit_photo.png",
            status = VerificationStatus.NOT_YET_IMPLEMENTED
        ),
        FoundationStatusItem(
            id = "git_lfs",
            title = "Git & Git LFS Ignore/Attribute Policy",
            detail = "Combined Unity + Android .gitignore and Git LFS .gitattributes ready; no remote .git repo attached in container",
            artifactPath = ".gitignore · .gitattributes",
            status = VerificationStatus.CONFIGURED
        ),
        FoundationStatusItem(
            id = "phase1_cockpit_code",
            title = "Phase 1: 3D RHD Cockpit, Camera & Mirror C# Modules",
            detail = "DXR.Cockpit runtime (procedural RHD cockpit, URP PBR catalog, DriverCameraRig, RenderTexture RightSideMirror), Editor scene menu & 9 EditMode tests",
            artifactPath = "UnityProject/Assets/DXR/Scripts/Cockpit/",
            status = VerificationStatus.IMPLEMENTED
        ),
        FoundationStatusItem(
            id = "unity_build",
            title = "Unity 6 LTS Editor Import & Scene Execution",
            detail = "Unity Editor is unavailable in this cloud Android container; run DXR → Phase 1 → Generate RHD Cockpit Verification Scene locally in Unity 6 LTS",
            artifactPath = "UnityProject/ → Unity Hub 6000.0 LTS",
            status = VerificationStatus.NOT_YET_TESTED
        ),
        FoundationStatusItem(
            id = "gameplay_boundary",
            title = "Physics, Live Gauges, Gearbox Sim & Music Playback",
            detail = "Intentionally deferred per Strict Phase 1 Boundary until Phases 2–6",
            artifactPath = "Phases 2–6 Roadmap",
            status = VerificationStatus.NOT_YET_IMPLEMENTED
        )
    )

    val cockpitCallouts: List<CockpitCalloutZone> = listOf(
        CockpitCalloutZone(
            id = "infotainment",
            badge = "01",
            title = "DXR Smart Infotainment (3D Dashboard Glass)",
            xFraction = 0.24f,
            yFraction = 0.31f,
            summary = "World-Space 3D canvas embedded in panoramic dash bezel: Now Playing, synchronized LRC/embedded Lyrics, and offline local Music Library bridged via native Android Media3 + SAF.",
            targetPhase = "Phase 5"
        ),
        CockpitCalloutZone(
            id = "cluster",
            badge = "02",
            title = "Dual-Dial Telemetry Instrument Cluster",
            xFraction = 0.54f,
            yFraction = 0.30f,
            summary = "0–8k RPM tachometer, 0–260 km/h speedometer, sub-gauges (temp/oil/fuel), and center digital readout. Replaces concept 'D' with live manual H-pattern R/N/1–5 gear telemetry.",
            targetPhase = "Phase 3"
        ),
        CockpitCalloutZone(
            id = "steering",
            badge = "03",
            title = "Right-Hand-Drive Steering Wheel (Original DXR)",
            xFraction = 0.54f,
            yFraction = 0.56f,
            summary = "900° lock-to-lock animated RHD wheel with matte charcoal leather rim, satin machined spokes, thumb switchgear, and clean unbranded/DXR center hub (zero OEM logos).",
            targetPhase = "Phase 1–2"
        ),
        CockpitCalloutZone(
            id = "console",
            badge = "04",
            title = "Piano Black Console → Manual H-Pattern Adaptation",
            xFraction = 0.18f,
            yFraction = 0.80f,
            summary = "Retains glossy piano-black surround and metallic rotary controller while integrating an authentic 5-speed + Reverse H-pattern manual gear lever and 3-pedal footwell.",
            targetPhase = "Phase 1–2"
        ),
        CockpitCalloutZone(
            id = "mirror",
            badge = "05",
            title = "Real-Time Right Wing Mirror",
            xFraction = 0.94f,
            yFraction = 0.21f,
            summary = "Dedicated staggered RenderTexture mirror camera reflecting real exterior highway lanes, guardrails, traffic, and day/night sky without breaking 60 FPS mobile budgets.",
            targetPhase = "Phase 1"
        ),
        CockpitCalloutZone(
            id = "exterior",
            badge = "06",
            title = "Streaming Exterior Biomes & Lighting",
            xFraction = 0.43f,
            yFraction = 0.10f,
            summary = "Multi-lane coastal highway at golden hour, expandable to Mountain, Country, Urban, Rural, Bridges & Tunnels with real URP headlights, rain wipers, fog, and wet-road reflections.",
            targetPhase = "Phase 4"
        )
    )

    val pbrMaterialSpecs: List<MaterialPbrSpec> = listOf(
        MaterialPbrSpec("Upper Dash & Wheel Rim", "Matte Obsidian Leather", Color(0xFF1A1D22), "0.00", "0.32"),
        MaterialPbrSpec("Seats & Lower Trim", "Perforated Cognac Leather", Color(0xFF9C5B33), "0.00", "0.38"),
        MaterialPbrSpec("Dash Horizontal Band", "Brushed Dark Gunmetal", Color(0xFF3E444D), "0.85", "0.60"),
        MaterialPbrSpec("Steering Spokes & Trim", "Satin Machined Silver", Color(0xFFC8CED6), "0.92", "0.76"),
        MaterialPbrSpec("Center Console Surround", "Glossy Piano Black", Color(0xFF0A0C10), "0.05", "0.92"),
        MaterialPbrSpec("Panoramic Display Glass", "Anti-Glare OLED Emissive", Color(0xFF0E233A), "0.00", "0.88")
    )

    val ambientPresets: List<AmbientLightSpec> = listOf(
        AmbientLightSpec("Blue", AmbientBlue),
        AmbientLightSpec("Purple", AmbientPurple),
        AmbientLightSpec("Red", AmbientRed),
        AmbientLightSpec("White", AmbientWhite),
        AmbientLightSpec("Cyan", AmbientCyan),
        AmbientLightSpec("Warm Amber", AmbientWarmAmber)
    )

    val architectureModules: List<ArchitectureModuleSpec> = listOf(
        ArchitectureModuleSpec(
            id = "phase1_cockpit_runtime",
            name = "DXR.Cockpit (3D RHD Blockout, Camera & Mirror)",
            assembly = "DXR.Cockpit · DXR.Cockpit.Editor · Tests.EditMode",
            domain = ModuleDomain.CORE,
            contractPath = "Scripts/Cockpit/CockpitHierarchyBuilder.cs",
            responsibility = "Original 3D RHD cockpit geometry, 6 URP PBR interior materials, anti-clipping DriverCameraRig, real-time RenderTexture right mirror, Editor scene generator, and 9 EditMode tests.",
            keyCapabilities = listOf("Procedural RHD dash, wheel pivot, 7-slot H-gate & 3 pedals", "Real Camera + RenderTexture mirror (15/30/60 Hz)", "Deterministic Unity Editor scene & Android ARM64 menu"),
            status = VerificationStatus.IMPLEMENTED
        ),
        ArchitectureModuleSpec(
            id = "vehicle_controller",
            name = "VehicleController",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.VEHICLE,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Master fixed-timestep orchestrator managing ignition states and publishing zero-allocation telemetry snapshots.",
            keyCapabilities = listOf("Ignition Off/Acc/Crank/Run/Stalled", "Deterministic FixedUpdate order", "Publishes VehicleTelemetrySnapshot"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "vehicle_physics",
            name = "VehiclePhysics & WheelSystem",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.VEHICLE,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Chassis Rigidbody weight transfer, aerodynamic drag, raycast suspension, and surface-dependent tire friction.",
            keyCapabilities = listOf("Dry/Wet/Gravel grip multipliers", "Pitch & roll cabin weight transfer", "Visual wheel spin & compression"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "engine_sim",
            name = "EngineSimulation",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.VEHICLE,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Physical RPM torque curve, idle governor, rev limiter, coolant heat, oil pressure, fuel burn, and stall model.",
            keyCapabilities = listOf("Torque curve by RPM", "Coolant °C & Oil Pressure bar", "Real fuel burn & stall detection"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "manual_gearbox",
            name = "ManualGearbox, ClutchSystem & TransmissionSystem",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.TRANSMISSION,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Authentic 5-speed + Reverse + Neutral H-pattern gearbox with clutch bite point, synchromesh checks, and engine braking.",
            keyCapabilities = listOf("Positions: R, N, 1, 2, 3, 4, 5", "Clutch threshold synchro validation", "Stalling & gear-dependent engine braking"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "steering_brake",
            name = "SteeringSystem & BrakeSystem",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.VEHICLE,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Ackermann steering geometry synced to 900° wheel mesh, speed damping, hydraulic brake bias, ABS, and handbrake.",
            keyCapabilities = listOf("900° steering wheel sync", "Front/rear hydraulic bias & ABS", "Handbrake/EPB rear lock"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "cluster_dash",
            name = "InstrumentCluster & DashboardController",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.VEHICLE,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Strict 1:1 visual telemetry binding for tachometer, speedometer, R/N/1–5 gear indicator, sub-gauges, and physical switches.",
            keyCapabilities = listOf("Zero fake/random animations", "Direct VehicleTelemetrySnapshot binding", "Hazard, wiper & dimmer switches"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "lighting_ctrl",
            name = "LightingController",
            assembly = "DXR.Vehicle",
            domain = ModuleDomain.ENVIRONMENT,
            contractPath = "Scripts/Vehicle/IVehicleSubsystems.cs",
            responsibility = "Real URP low-beam/high-beam projector headlights, dash illumination, footwells, and 6 customizable cabin ambient colors.",
            keyCapabilities = listOf("IES cookie headlight projection", "Auto-headlight luminance trigger", "Blue/Purple/Red/White/Cyan/Amber cabin glow"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "world_weather",
            name = "WorldStreaming, TimeOfDay & WeatherController",
            assembly = "DXR.Environment",
            domain = ModuleDomain.ENVIRONMENT,
            contractPath = "Scripts/Environment/IEnvironmentSystems.cs",
            responsibility = "Floating-origin road biome streaming, 24h Sunrise/Day/Sunset/Night skybox & sun/moon lighting, rain/fog/wet-road physics.",
            keyCapabilities = listOf("8 future biomes + bridges & tunnels", "Wet-road smoothness & reflection modulation", "Rain-responsive wipers & pooled traffic"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "infotainment",
            name = "DXR Smart Infotainment & AndroidAudioBridge",
            assembly = "DXR.Infotainment",
            domain = ModuleDomain.INFOTAINMENT,
            contractPath = "Scripts/Infotainment/IInfotainmentContracts.cs",
            responsibility = "3D dashboard Now Playing, Lyrics, and Music Library screens backed by native Android SAF + Media3 ExoPlayer offline metadata.",
            keyCapabilities = listOf("Real local phone audio playback", "Offline tags, artwork & .lrc sync", "Play-compliant SAF storage + MediaSession"),
            status = VerificationStatus.CONFIGURED
        ),
        ArchitectureModuleSpec(
            id = "core_input_audio",
            name = "DXR.Core, DXR.Input & VehicleAudioSystem",
            assembly = "DXR.Core · DXR.Input · DXR.Audio",
            domain = ModuleDomain.CORE,
            contractPath = "Scripts/Core/DxrLogger.cs",
            responsibility = "Structured DxrLogger, DxrResult<T> error handling, multi-touch Android driving input, and multi-band RPM spatial audio.",
            keyCapabilities = listOf("Zero-GC telemetry struct contracts", "Touch steer, pedals & H-shifter input", "RPM engine loops, shift clunk & rain SFX"),
            status = VerificationStatus.CONFIGURED
        )
    )

    val urpTiers: List<UrpTierSpec> = listOf(
        UrpTierSpec("URP_Mobile_Low", "30 FPS", "Off", "0.80x", "1024px · 1 Cascade · 35m", "256×128 @ 30Hz"),
        UrpTierSpec("URP_Mobile_Medium", "60 FPS", "2x MSAA", "0.95x", "2048px · 2 Cascades · 60m", "384×192 @ 30Hz"),
        UrpTierSpec("URP_Mobile_High", "60 FPS", "4x MSAA", "1.00x", "2048px · 3 Cascades · 90m", "512×256 @ 60Hz")
    )

    val roadmapPhases: List<RoadmapPhaseSpec> = listOf(
        RoadmapPhaseSpec(
            phaseNumber = 0,
            title = "Master Foundation & Visual Architecture",
            statusLabel = "COMPLETE",
            isCurrent = false,
            deliverables = listOf(
                "Repository & environment audit + Unity 6 LTS / URP 17 verification",
                "Visual reference preservation & PBR art direction guide",
                "6 Unity .asmdef assemblies & C# architectural contracts",
                "Git/LFS config, Asset License register, Build & Testing guides"
            ),
            exitGate = "Approved and preserved cleanly with zero regressions."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 1,
            title = "3D RHD Cockpit Blockout & Driver Camera",
            statusLabel = "SOURCE COMPLETE · UNITY EDITOR VERIFY",
            isCurrent = true,
            deliverables = listOf(
                "Original 3D RHD cabin mesh (dash, wheel pivot, 7-slot H-shifter, 3 pedals, seats, doors)",
                "URP PBR CockpitMaterialCatalog (obsidian, perforated cognac, gunmetal, silver, piano black, OLED)",
                "Calibrated RHD DriverCameraRig & genuine RenderTexture RightSideMirrorRenderer",
                "Unity Editor scene generator, Android ARM64 config menu & 9 EditMode tests"
            ),
            exitGate = "Validate scene & EditMode tests in Unity 6 LTS; STOP for approval before Phase 2."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 2,
            title = "Vehicle Physics & Manual H-Pattern Gearbox",
            statusLabel = "PLANNED",
            isCurrent = false,
            deliverables = listOf(
                "EngineSimulation, ClutchSystem & 5-speed + Reverse ManualGearbox",
                "Suspension, Ackermann steering, hydraulic brakes & ABS",
                "Android multi-touch pedals, steering & H-pattern shifter controls"
            ),
            exitGate = "Clutch-gated shifting, stalling, and engine braking pass EditMode & PlayMode tests."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 3,
            title = "Live Instrument Cluster & Interactive Cabin",
            statusLabel = "PLANNED",
            isCurrent = false,
            deliverables = listOf(
                "1:1 telemetry binding to RPM, speed, gear (R/N/1–5), temp, oil & fuel",
                "900° steering wheel sync, animated H-shifter, switches & wipers"
            ),
            exitGate = "Zero decorative gauge animations; all needles match physics within ±0.5°."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 4,
            title = "Exterior World Streaming, Day/Night & Weather",
            statusLabel = "PLANNED",
            isCurrent = false,
            deliverables = listOf(
                "Coastal highway vertical slice + modular biome streaming & pooled traffic",
                "24h Sun/Moon URP lighting, IES projector headlights & 6 ambient cabin colors",
                "Rain particles, wet-road specular shader, fog & rain-responsive wipers"
            ),
            exitGate = "Floating-origin streaming & real URP night lighting sustain mobile frame budgets."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 5,
            title = "DXR Smart Infotainment & Android Audio Bridge",
            statusLabel = "PLANNED",
            isCurrent = false,
            deliverables = listOf(
                "3D dashboard Now Playing, Lyrics & Music Library screens",
                "Native Kotlin AAR using SAF + Media3 ExoPlayer + offline tag/artwork extraction",
                "Embedded & local .lrc synchronized lyrics with auto/manual scroll"
            ),
            exitGate = "Real user-selected local audio plays offline with live synced lyrics on 3D dash."
        ),
        RoadmapPhaseSpec(
            phaseNumber = 6,
            title = "Spatial Vehicle Audio, Profiling & Release APK",
            statusLabel = "PLANNED",
            isCurrent = false,
            deliverables = listOf(
                "Multi-band RPM engine loops, cabin acoustics, tire/wind/rain audio",
                "ASTC textures, LODs, thermal/FPS tuning & signed ARM64 release APK"
            ),
            exitGate = "Verified installable Unity 6 Android APK passing full hardware QA."
        )
    )
}
