# DXR Cockpit Simulator — Asset, Dependency & Licensing Register

**Studio:** DXR Studios  
**Policy Effective:** Phase 0 Foundation

---

## 1. Originality, Ownership & Licensing Policy

1. **DXR Original IP:** All C# gameplay/architecture scripts, Kotlin Android bridge code, shaders, 3D cockpit models, UI layouts, and documentation authored under `Assets/DXR/`, `Documentation/`, and `app/` are original works of **DXR Studios**.
2. **Prohibited Licenses:** No **GPL**, **AGPL**, or viral copyleft libraries or assets may be introduced into the Unity project or Android native bridge without explicit written approval from DXR Studios leadership.
3. **Zero Proprietary Copying:** Real-world automotive manufacturer logos, trademarked emblems, ripped 3D vehicle meshes, or unauthorized third-party source code are strictly forbidden.
4. **Clear Attribution Separation:** Third-party Unity packages, Android Jetpack libraries, fonts, and open-license assets MUST be logged in the register below prior to integration.

---

## 2. Unity 6 LTS Package Register (Planned / Configured in `UnityProject/Packages/manifest.json`)

| Name | Version | Source | License | Intended Usage | Attribution Requirements |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Unity Engine Runtime & Built-in Modules | `6000.0` LTS (e.g., `6000.0.48f1+`) | Unity Technologies (Unity Hub) | Unity Terms of Service / Companion License | Core 3D game engine, Android IL2CPP runtime | Per Unity EULA; splash/license compliance per DXR Unity tier |
| `com.unity.render-pipelines.universal` (URP) | `17.0.4` (bundled with Unity 6.0 LTS) | Unity Registry | Unity Companion License | Mobile-optimized PBR rendering, Render Graph, lighting, shadows | None beyond Unity EULA |
| `com.unity.inputsystem` | `1.13.1` | Unity Registry | Unity Companion License | Multi-touch Android steering, pedals, H-pattern shifter & gamepad input | None beyond Unity EULA |
| `com.unity.ugui` | `2.0.0` | Unity Registry | Unity Companion License | 3D World-Space Infotainment & Instrument Cluster UI canvas + TMP | None beyond Unity EULA |
| `com.unity.cinemachine` *(Phase 1 planned)* | `3.1.x` | Unity Registry | Unity Companion License | Smooth first-person driver camera rig, look-glance & head-sway damping | None beyond Unity EULA |
| `com.unity.splines` *(Phase 4 planned)* | `2.7.x` | Unity Registry | Unity Companion License | Modular highway, mountain, and coastal road spline authoring | None beyond Unity EULA |
| `com.unity.test-framework` | `1.4.6` | Unity Registry | Unity Companion License | EditMode & PlayMode automated unit/integration testing | None beyond Unity EULA |

---

## 3. Android & Companion Layer Dependency Register

| Name | Version | Source | License | Intended Usage | Attribution Requirements |
| :--- | :--- | :--- | :--- | :--- | :--- |
| AndroidX Core KTX / Lifecycle / Activity Compose | `1.18.0` / `2.8.7` / `1.10.1` | Google Maven (`google()`) | Apache License 2.0 | Android Phase 0 Companion Console & future native plugin lifecycle | Retain Apache 2.0 NOTICE in release licenses screen |
| Jetpack Compose BOM & Material 3 | `2024.09.00` | Google Maven (`google()`) | Apache License 2.0 | Android Phase 0 Companion Architecture Console UI | Retain Apache 2.0 NOTICE |
| Kotlin Coroutines (`core`, `android`) | `1.10.2` | Maven Central | Apache License 2.0 | Asynchronous state management and future Android audio bridge | Retain Apache 2.0 NOTICE |
| AndroidX Media3 ExoPlayer *(Phase 5 planned)* | `1.5.x`+ | Google Maven (`google()`) | Apache License 2.0 | Native Android local audio playback & MediaSessionService for DXR Infotainment | Retain Apache 2.0 NOTICE |
| Space Grotesk Font | Google Fonts static TTF | Google Fonts (`font-util`) | SIL Open Font License 1.1 | Geometric automotive display typography | Include OFL 1.1 notice in app legal credits |
| Inter Font | Google Fonts static TTF | Google Fonts (`font-util`) | SIL Open Font License 1.1 | Cockpit & console UI body typography | Include OFL 1.1 notice in app legal credits |
| JetBrains Mono Font | Google Fonts static TTF | Google Fonts (`font-util`) | SIL Open Font License 1.1 | Telemetry, paths, and architecture readouts | Include OFL 1.1 notice in app legal credits |

---

## 4. Visual Reference & Art Asset Register

| Name | Version / Date | Source | License / Ownership | Intended Usage | Attribution Requirements |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ref_02_dxr_cockpit_concept.png` | Phase 0 (2026) | User-supplied DXR Concept Reference | DXR Studios internal design reference | Art direction reference ONLY (not bundled into Unity game build) | Internal reference; do not ship inside final game APK |
| `ref_01_rhd_cockpit_photo.png` | Pending upload | User-supplied Cockpit Photograph | Internal visual reference | Interior proportion/material reference ONLY (never shipped in APK) | Internal reference; do not ship inside final game APK |
| `dxr_cockpit_icon_fg` | Phase 0 (2026) | Original DXR Phase 0 generated launcher emblem | DXR Studios | Adaptive Android launcher icon for Phase 0 Console | Original project asset |
| Future 3D Models, Textures & Audio (`Assets/DXR/Art`, `Assets/DXR/Audio`) | Phases 1–6 | DXR Studios original creation / vetted CC0 / MIT / Commercial licenses | Must be recorded before import | In-game 3D cockpit, world environments, vehicle SFX | Register every external pack here before committing |
