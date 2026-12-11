# DXR Cockpit Simulator — Master System Architecture (Phase 0)

**Studio:** DXR Studios  
**Target Platform:** Android (ARM64, Android 10+ / API 29 min for Unity 6 production target; API 35/36 target SDK)  
**Game Engine:** Unity 6 LTS (`6000.0` LTS line)  
**Render Pipeline:** Universal Render Pipeline (URP 17 — `com.unity.render-pipelines.universal` `17.0.x`)  
**Language:** C# (Unity Runtime & Editor), Kotlin (Android Native Infotainment Bridge & Phase 0 Companion Console)  
**Phase Status:** Phase 0 — Master Foundation & Architectural Contracts Only

---

## 1. Architectural Principles

1. **Simulation-First Telemetry (Zero Fake Gauges):** Every needle, digital readout, warning lamp, and audio layer MUST consume real telemetry published by `VehicleTelemetrySnapshot` from the vehicle physics loop (`FixedUpdate`). Random or decorative animations for RPM, speed, fuel, coolant temperature, or oil pressure are strictly forbidden.
2. **True First-Person 3D Cockpit:** The driver's seat is an authentic 3D right-hand-drive (RHD) cabin rendered in URP with real PBR materials, real mirrors, and real lighting. Flat image overlays or screen-space tinted rectangles for night/ambient lighting are prohibited.
3. **Strict Modularity via Unity Assembly Definitions (`.asmdef`):** Every subsystem compiles into an isolated C# assembly with explicit, acyclic dependencies. Pure simulation math (engine, clutch, gearbox, lyrics parser) carries zero `UnityEngine.MonoBehaviour` coupling where feasible so it can be unit-tested rapidly in EditMode.
4. **Mobile-First Performance Budget:** Target steady 60 FPS on mid-to-upper Android SoCs (Adreno 650+ / Mali-G78+) with a 30 FPS Battery-Saver mode, Vulkan primary graphics API with OpenGL ES 3.2 fallback, URP Render Graph memory aliasing, SRP Batcher, GPU Instancing, and zero per-frame GC allocations in hot loops.
5. **Original DXR IP:** All 3D models, shaders, UI graphics, and code under `Assets/DXR/` are independently authored by DXR Studios without third-party automotive logos or copied proprietary assets.

---

## 2. High-Level System Topology

```text
+---------------------------------------------------------------------------------+
|                              DXR.Core (Bootstrap)                               |
|  DxrLogger · ServiceRegistry · EventBus · GraphicsQualityManager · SaveConfig   |
+----------------------------------------+----------------------------------------+
                                         |
        +--------------------------------+-------------------------------+
        |                                |                               |
        v                                v                               v
+-----------------------+   +-------------------------+   +---------------------------+
|     DXR.Vehicle       |   |     DXR.Environment     |   |     DXR.Infotainment      |
|  - VehicleController  |   |  - WorldStreamingMgr    |   |  - InfotainmentController |
|  - VehiclePhysics     |   |  - RoadSplineChunker    |   |  - NowPlayingView         |
|  - EngineSimulation   |   |  - TrafficPoolManager   |   |  - LyricsSyncEngine       |
|  - TransmissionSystem |   |  - TimeOfDayController  |   |  - MusicLibraryService    |
|  - ManualGearbox      |   |  - WeatherController    |   |  - AndroidAudioBridge     |
|  - ClutchSystem       |   |  - LightingEnvironment  |   |    (Kotlin AAR / Media3)  |
|  - SteeringSystem     |   +-------------------------+   +---------------------------+
|  - BrakeSystem        |                |                               |
|  - WheelSystem        |                v                               |
|  - VehicleAudioSystem |   +-------------------------+                  |
|  - DashboardController|   |     DXR.Cockpit         |                  |
|  - InstrumentCluster  |   |  - DriverCameraRig      |                  |
|  - LightingController |   |  - MirrorRenderBudget   |                  |
+-----------+-----------+   |  - CabinAmbientLighting |                  |
            |               |  - InteractiveControls  |                  |
            v               +-------------------------+                  |
+---------------------------------------------------------------------------------+
|                              DXR.Input (Android)                                |
|  TouchSteering · Pedals (Throttle/Brake/Clutch) · H-Pattern Shifter · Switches  |
+---------------------------------------------------------------------------------+
```

---

## 3. Assembly Definition (`.asmdef`) Strategy

Each assembly lives under `UnityProject/Assets/DXR/Scripts/<Module>/` with `rootNamespace` prefixed `DXR.*`:

| Assembly Name | Root Namespace | References | Purpose |
| :--- | :--- | :--- | :--- |
| `DXR.Core` | `DXR.Core` | *(none)* | Logging, error handling, telemetry structs, cockpit/camera/mirror/vehicle interfaces, quality profiles, service contracts. |
| `DXR.Cockpit` | `DXR.Cockpit` | `DXR.Core` | Original 3D RHD cockpit builder, URP PBR material catalog, `DriverCameraRig`, `RightSideMirrorRenderer`, `SteeringWheelVisual`, `ManualShifterVisual`, `DashboardAssembly`, `CockpitRig`. |
| `DXR.Cockpit.Editor` | `DXR.Cockpit.Editor` | `DXR.Core`, `DXR.Cockpit` | Editor-only deterministic scene generator, PBR material/RenderTexture asset creator, and Android ARM64 PlayerSettings configurator. |
| `DXR.Cockpit.Tests.EditMode` | `DXR.Cockpit.Tests.EditMode` | `DXR.Core`, `DXR.Cockpit`, `DXR.Cockpit.Editor` | NUnit EditMode validation suite for hierarchy, PBR materials, RHD camera bounds, RenderTexture mirror, and Android config. |
| `DXR.Input` | `DXR.Input` | `DXR.Core`, `Unity.InputSystem` | Mobile touch controls, H-pattern shifter gestures, steering wheel/tilt/buttons, camera switches. |
| `DXR.Vehicle` | `DXR.Vehicle` | `DXR.Core` | Physics, engine, clutch, manual gearbox, steering, brakes, wheels, audio, dashboard, cluster, lights. |
| `DXR.Environment` | `DXR.Environment` | `DXR.Core` | Day/night sun & moon cycles, skybox blending, weather, road chunks, traffic pooling, exterior lights. |
| `DXR.Infotainment` | `DXR.Infotainment` | `DXR.Core` | 3D dashboard UI state machine (Now Playing, Lyrics, Library), LRC parser, Android native bridge wrapper. |
| `DXR.Audio` | `DXR.Audio` | `DXR.Core` | Engine synthesis/loop crossfading, cabin impulse filtering, tire/wind/rain spatial audio routing. |

> **Dependency Rule:** `DXR.Vehicle`, `DXR.Environment`, and `DXR.Infotainment` MUST NOT directly reference each other. Cross-domain telemetry flows strictly through immutable value-type snapshots (`VehicleTelemetrySnapshot`, `EnvironmentStateSnapshot`) defined in `DXR.Core`.

---

## 4. First-Person Cockpit Camera & Mirror Architecture

- **Primary Perspective:** Right-Hand-Drive (RHD) driver eye-point positioned behind the right-side steering wheel (`X ≈ +0.36m`, `Y ≈ +1.14m`, `Z ≈ -0.18m` relative to cabin origin — exact metrics refined in Phase 1).
- **Field of View:** Default horizontal-calibrated vertical FOV `56°–62°` tuned for 19.5:9 / 20:9 mobile landscape screens so the player simultaneously sees:
  1. Complete steering wheel & instrument cluster behind it.
  2. Panoramic DXR infotainment display extending across center-left dashboard.
  3. Center console shifter / rotary zone (lower-left peripheral).
  4. Front windshield with generous road horizon visibility.
  5. Right A-pillar, side window, door controls, and functional right wing mirror.
- **Future Camera Extensibility:** `IDriverCameraRig` supports smooth damped seat height/fore-aft adjustment, FOV slider (`48°–72°`), look-left/look-right quick glance, and subtle G-force head sway (toggleable for motion comfort).
- **Side Mirrors & Rearview Mirror:** Dedicated low-resolution `RenderTexture` cameras (`256×128` Low, `384×192` Medium, `512×256` High) with reduced far-clip planes, LOD bias `+1`, shadow casting disabled in mirror pass, and staggered refresh (alternating frames on Low/Medium tiers) to preserve mobile frame pacing.

---

## 5. Vehicle System Architecture (13 Independent Modules)

All modules reside under `UnityProject/Assets/DXR/Scripts/Vehicle/` and implement clean contracts defined in `DXR.Core`:

| # | Module | Folder | Responsibilities |
| :-: | :--- | :--- | :--- |
| 1 | `VehicleController` | `Vehicle/` | Orchestrates input ingestion, fixed-timestep simulation order, ignition state machine (`Off -> Accessory -> Cranking -> Running -> Stalled`), and publishes `VehicleTelemetrySnapshot`. |
| 2 | `VehiclePhysics` | `Vehicle/Physics/` | Chassis `Rigidbody` forces, aerodynamic drag/downforce, center-of-mass stability, weight transfer (pitch/roll), and tire slip integration. |
| 3 | `EngineSimulation` | `Vehicle/Engine/` | Torque curve lookup by RPM, idle governor, rev limiter, thermal model (coolant °C), oil pressure model (bar/PSI), fuel burn rate (L/h), starter cranking, and stall detection. |
| 4 | `TransmissionSystem` | `Vehicle/Transmission/` | Coordinates power delivery between `EngineSimulation`, `ClutchSystem`, `ManualGearbox`, final drive differential, and driven wheels. |
| 5 | `ManualGearbox` | `Vehicle/Transmission/` | Strict 5-speed + Reverse + Neutral H-pattern gearbox (`R, N, 1, 2, 3, 4, 5`), gear ratios, synchromesh engagement validation, gear grind rejection if clutch insufficient, and engine braking back-torque. |
| 6 | `ClutchSystem` | `Vehicle/Transmission/` | Continuous clutch pedal travel (`0.0` released to `1.0` fully depressed), friction bite-point curve, clutch slip thermal wear, and torque transfer clamping. |
| 7 | `SteeringSystem` | `Vehicle/Steering/` | Rack-and-pinion Ackermann wheel angles, speed-sensitive steering damping, self-aligning torque, and 900° (2.5 turns lock-to-lock) steering wheel mesh rotation sync. |
| 8 | `BrakeSystem` | `Vehicle/Brakes/` | Hydraulic brake pressure distribution (front/rear bias), ABS modulation on wheel lockup, handbrake/EPB rear lock, and brake disc heat fade. |
| 9 | `WheelSystem` | `Vehicle/Wheels/` | Custom raycast/spherecast suspension & Pacejka-inspired lateral/longitudinal tire grip per wheel, surface friction multiplier (dry asphalt, wet road, gravel), and visual wheel spin/compression. |
| 10 | `VehicleAudioSystem` | `Audio/` | Multi-band RPM engine loops (idle/mid/high, on-load vs off-load), starter motor, gear shift clunk, tire scrub/squeal, wind noise, and rain-on-glass cabin acoustics. |
| 11 | `DashboardController` | `Dashboard/` | Drives physical dashboard switches, hazard flasher, wiper stalk/blades, climate readout illumination, and cabin ambient light intensity. |
| 12 | `InstrumentCluster` | `InstrumentCluster/` | Binds real `VehicleTelemetrySnapshot` directly to tachometer needle (`0–8k RPM`), speedometer needle (`0–260 km/h`), digital speed/gear (`R/N/1-5`), trip/odometer, fuel, coolant temp, oil pressure, and telltale icons. |
| 13 | `LightingController` | `Lighting/` | Controls real URP low-beam & high-beam projector headlights, brake/reverse/turn exterior lights, instrument backlight dimmer, cabin ambient color presets, and footwell lights. |

---

## 6. Manual H-Pattern Gearbox Specification

- **Supported Positions:** `Reverse (-1)`, `Neutral (0)`, `1st (1)`, `2nd (2)`, `3rd (3)`, `4th (4)`, `5th (5)`.
- **Core Rules:**
  - Shifting out of Neutral or between gears requires clutch depression beyond the configurable synchromesh threshold (default `>= 0.72` pedal travel), otherwise shift is blocked with a mechanical synchro grind feedback event.
  - Releasing the clutch too rapidly in a forward/reverse gear without sufficient throttle torque causes `EngineRpm` to fall below `StallRpm` (`~450 RPM`), triggering `IgnitionState.Stalled` until the driver depresses the clutch and re-cranks the starter.
  - Lifting throttle while in gear with clutch engaged applies realistic gear-ratio-multiplied **engine braking** deceleration.
  - No automatic shift override replaces the manual gearbox.

---

## 7. Exterior Environment, Day/Night & Weather Architecture

### 7.1 Streaming World & Biome Architecture
- **Modular Road Segments:** Spline-authored road tiles (Highway, Country, Mountain, Coastal, Urban, Rural, Bridges, Tunnels) streamed asynchronously around the player vehicle via additive scenes / pooled prefabs with strict floating-origin rebasing every `2,000m` to prevent single-precision float jitter.
- **LOD & Pooling:** 3-tier LOD groups on roadside buildings, vegetation, guardrails, streetlights, and AI traffic vehicles; zero runtime `Instantiate`/`Destroy` during driving via pre-warmed object pools.

### 7.2 Physically Grounded Day/Night & Lighting
- **Continuous 24-Hour Cycle:** Sunrise (`05:30–07:30`), Daytime (`07:30–17:00`), Sunset (`17:00–19:30`), Nighttime (`19:30–05:30`).
- **Real URP Lighting Only:**
  - One primary directional light (Sun by day, Moon by night with calibrated color temperature & soft PCF shadows).
  - Procedural / blended HDR Skybox + periodic low-cost Ambient Probe updates.
  - Functional vehicle headlights: URP Spot Lights with custom IES-style cookie textures for authentic low-beam cutoff and long-throw high-beam illumination.
  - Nighttime environment: Distance-culled pooled streetlight point/spot lights + emissive distant building windows + planar/probe wet-road specular reflections.
- **Customizable Cabin Ambient Lighting:** Real low-range URP interior point/tube-emissive strips + footwell lights supporting presets: **Blue**, **Purple**, **Red**, **White**, **Cyan**, **Warm Amber**, plus brightness dimming linked to headlight state.

### 7.3 Weather Architecture
- **States:** `Clear`, `Cloudy`, `Rain`, `Fog`, `WetRoad` (smoothly interpolated transition weights).
- **Physical Responses:**
  - `WetRoad` dynamically raises road shader smoothness and reflection intensity while lowering tire grip coefficient in `WheelSystem`.
  - `Rain` spawns GPU-instanced rain particles, animated windshield raindrop normal map shader cleared by wiper blade sweep mask, and triggers automatic rain-sensing wipers + automatic headlights when luminance drops.
  - `Fog` modulates URP exponential distance fog density and reduces headlight throw visibility realistically.

---

## 8. DXR Smart Infotainment System Architecture

Integrated directly onto the 3D panoramic dashboard screen mesh using a high-DPI World-Space Canvas / dedicated UI RenderTexture with curved UV projection and subtle glass specular reflection.

### 8.1 Primary Screens
1. **Now Playing:** Track title, artist, album, release year, genre, embedded album artwork, seekable progress bar, play/pause, previous/next, shuffle, repeat, volume, and docked synchronized lyrics preview (matching Reference Image 2).
2. **Lyrics:** Full synchronized lyric viewer supporting embedded tags (`USLT`/`SYLT`) and sidecar local `.lrc` files (`[mm:ss.xx]`), active-line highlight, smooth auto-scroll, manual touch-scroll override with auto-resume, and optional opt-in online lookup when connected (never required offline).
3. **Music Library:** Browse local audio folders/files, playlists, artists, albums, and tracks selected from device storage.

### 8.2 Android Native Storage & Audio Bridge (Google Play Policy Compliant)
To avoid Unity's `UnityWebRequestMultimedia` limitations and ensure strict Android 13–16 / Google Play compliance:
- **Native Kotlin Android Library (`.aar`)** bundled into `Assets/DXR/Plugins/Android/` and bridged to C# via `IAndroidAudioBridge`.
- **Zero Broad Storage Abuse:** Uses Android **Storage Access Framework (`ACTION_OPEN_DOCUMENT_TREE` / `ACTION_OPEN_DOCUMENT`)** with persistable URI permissions (or targeted `READ_MEDIA_AUDIO` ONLY if full library scanning is explicitly opted-in, never broad legacy `READ_EXTERNAL_STORAGE`).
- **Playback Engine:** AndroidX **Media3 ExoPlayer** running inside a `MediaSessionService` (`foregroundServiceType="mediaPlayback"` declared explicitly in manifest) for gapless native decoding (MP3, FLAC, OGG, M4A/AAC, WAV), hardware audio focus management, and optional background playback.
- **Offline Metadata Extraction:** Native `MediaMetadataRetriever` / tag parser extracts title, artist, album, year, genre, duration, embedded artwork byte arrays, and embedded lyrics entirely offline without network access.

---

## 9. Naming Conventions, Error Handling & Logging Standards

- **C# Naming:**
  - Namespaces: `DXR.<Subsystem>` (e.g., `DXR.Vehicle.Transmission`)
  - Interfaces: `I<PascalCase>` (e.g., `IManualGearbox`, `IInfotainmentService`)
  - Events: `On<PastTenseOrAction>` (e.g., `OnGearChanged`, `OnEngineStalled`)
  - Private serialized fields: `[SerializeField] private float _redlineRpm = 7200f;`
  - Constants: `UPPER_SNAKE_CASE` or `PascalCase` public `const`
- **Asset Naming:**
  - `SM_` Static Mesh, `SK_` Skinned Mesh, `M_` Material, `T_<Name>_<D|N|ORM|E>` Texture (Diffuse, Normal, Occlusion/Roughness/Metallic, Emissive), `PF_` Prefab, `SFX_` Audio, `UI_` Sprite, `SO_` ScriptableObject.
- **Error Handling & Logging:**
  - Direct `Debug.Log` calls are banned in production code; all modules log through `DXR.Core.DxrLogger` with structured categories (`Core`, `Vehicle`, `Transmission`, `Cockpit`, `Infotainment`, `Environment`, `AndroidBridge`) and compile-time stripping of verbose logs in Release builds.
  - All native Android JNI bridge calls MUST wrap exceptions into typed `DxrResult<T>` values so a corrupt audio file or revoked URI permission never crashes the Unity runtime.
