# DXR Cockpit Simulator — Phased Development Roadmap

**Studio:** DXR Studios  
**Current Gate:** Phase 1 — 3D RHD Cockpit Blockout & Driver Camera (Source & Editor Automation Complete — Pending Unity 6 LTS Editor Import & Explicit User Approval for Phase 2)

---

## Phase Overview

| Phase | Milestone Title | Primary Deliverables | Exit Gate Criteria |
| :---: | :--- | :--- | :--- |
| **0** | **Master Foundation & Visual Architecture** *(Complete)* | Environment audit, visual reference guide, Unity 6 LTS + URP 17 configuration templates, `Assets/DXR/` structure, C# module contracts & `.asmdef` graph, Git/LFS workflow, license register, build & testing guides, Android Phase 0 Console. | Completed & approved to enter Phase 1. |
| **1** | **3D RHD Cockpit Blockout & Driver Camera** *(Current — Source Complete)* | Original 3D RHD cockpit generator (`DXR.Cockpit`), URP PBR `CockpitMaterialCatalog`, `DriverCameraRig`, genuine `RightSideMirrorRenderer` (Camera + RenderTexture), `SteeringWheelVisual`, `ManualShifterVisual` (7-slot H-pattern + 3 pedals), basic highway verification track, Unity Editor scene generator (`DXR.Cockpit.Editor`), and 9 NUnit EditMode tests (`DXR.Cockpit.Tests.EditMode`). | Open in Unity 6 LTS, run `DXR/Phase 1/Generate RHD Cockpit Verification Scene` & EditMode tests; STOP for explicit user approval before Phase 2. |
| **2** | **Core Vehicle Physics & Manual H-Pattern Gearbox** | `VehiclePhysics`, `EngineSimulation`, `ClutchSystem`, `ManualGearbox` (`R/N/1-5`), `TransmissionSystem`, `SteeringSystem`, `BrakeSystem`, `WheelSystem`, ignition & stalling, engine braking, and Android touch controls (steering, clutch, brake, throttle, H-pattern shifter). | Vehicle drives smoothly on a test track; shifting requires clutch engagement; improper clutch release stalls engine; EditMode unit tests pass. |
| **3** | **Live Instrument Cluster & Interactive Cockpit** | Live `InstrumentCluster` wired 100% to `VehicleTelemetrySnapshot` (RPM needle, speedometer, `R/N/1-5` gear indicator, coolant temp, oil pressure, fuel, trip/ODO), `DashboardController`, steering wheel 900° mesh sync, shifter animation, and physical switches. | Zero fake/random gauge animations; every dial and telltale matches physics telemetry within `< 1 frame` latency. |
| **4** | **Exterior World Streaming, Day/Night & Weather** | Modular streaming road biomes (Coastal Highway first matching Reference 2, then Mountain, Country, Urban, Rural, Bridges, Tunnels), pooled AI traffic, 24h Day/Night cycle, functional URP low/high-beam headlights, customizable cabin ambient lighting (Blue, Purple, Red, White, Cyan, Warm Amber), rain/fog/wet-road shaders & wipers. | Real URP headlights illuminate road at night; wet-road reflections and rain wipers react to live weather state; floating-origin rebasing prevents jitter over 50+ km drives. |
| **5** | **DXR Smart Infotainment System & Android Audio Bridge** | World-Space 3D dashboard UI (Now Playing, Lyrics, Music Library), native Android Kotlin AAR using Storage Access Framework + Media3 ExoPlayer + offline metadata extractor, local `.lrc` & embedded synchronized lyrics with auto/manual scroll, and optional online lookup. | User selects real local audio files from Android device storage, sees real embedded album art & metadata, hears hardware-decoded audio, and watches live highlighted lyrics on the 3D dashboard. |
| **6** | **Spatial Vehicle Audio, Mobile Optimization & Release APK** | Multi-band RPM engine synthesis, cabin acoustics, tire/wind/rain audio, LOD & shader variant stripping, texture ASTC compression, thermal/frame-pacing tuning (Low/Medium/High/Ultra presets), full QA sweep, signed release APK/AAB. | Sustained 30/60 FPS across target Android devices, zero memory leaks, clean license audit, installable release APK verified on physical Android hardware. |

---

## Strict Phase 0 Boundary Enforcement

The following are **explicitly deferred** until Phases 1–6 and are intentionally NOT implemented in Phase 0:
- Full vehicle physics / tire friction solvers
- 3D cockpit modeling or PBR texturing
- Complete exterior road environments & traffic AI
- Working dashboard gauge needles
- Functional manual transmission gameplay
- Actual local music file playback & Media3 ExoPlayer streaming
- Real-time lyrics synchronization
- Complete day/night & weather gameplay loop
