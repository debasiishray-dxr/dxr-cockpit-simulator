# DXR Cockpit Simulator — Testing & Verification Strategy

**Studio:** DXR Studios  
**Scope:** Multi-layer automated testing, hardware profiling, and verification gates across Phases 0–6.

---

## 1. Testing Pyramid

| Layer | Framework / Tool | Target Code | Execution Cadence |
| :--- | :--- | :--- | :--- |
| **L1 — Pure C# Simulation Unit Tests** | Unity Test Framework (**EditMode**) | `EngineSimulation`, `ClutchSystem`, `ManualGearbox`, `LrcLyricsParser`, `VehicleTelemetrySnapshot` | Every commit / CI PR |
| **L2 — Unity Scene Integration Tests** | Unity Test Framework (**PlayMode**) | `VehicleController` ignition-to-drive loop, `InstrumentCluster` telemetry binding, `LightingController` day/night transitions, `WeatherController` | Nightly & pre-phase gate |
| **L3 — Android Native Bridge Tests** | JUnit 4 + **Robolectric** (JVM) | Android Phase 0 Console & Phase 5 Kotlin Storage Access Framework / Media3 / Metadata extraction bridge | Every Android Gradle build |
| **L4 — On-Device Performance & Thermal QA** | Unity Profiler, Android GPU Inspector (AGI), Perfetto | Real Android ARM64 devices (Low / Mid / Flagship tiers): frame pacing, draw calls, memory footprint, battery/thermal throttling | End of Phases 1, 4, 5, 6 |

---

## 2. Critical Verification Scenarios by Phase

- **Phase 0 (Current):**
  - Verify repository structure matches `ARCHITECTURE.md` with zero unnecessary empty placeholder files.
  - Verify all 6 `.asmdef` files have acyclic dependency graphs and valid JSON syntax.
  - Verify Phase 0 C# contracts compile cleanly once imported into Unity 6 LTS.
  - Verify the Android Phase 0 Companion Console compiles via `./gradlew` / `compile_applet` with zero errors.
- **Phase 2 (Manual Transmission & Physics):**
  - Shifting `1 -> 2` with clutch `< 0.72` MUST reject shift and emit `ShiftResult.RejectedClutchNotDepressed`.
  - Releasing clutch in `1st` gear at `0%` throttle from standstill MUST drop RPM below `StallRpm` and transition `IgnitionState` to `Stalled`.
  - Lifting throttle in `2nd` gear at `50 km/h` MUST produce negative longitudinal acceleration (engine braking) exceeding `Neutral` coasting drag.
- **Phase 3 (Telemetry Honesty Audit):**
  - Inject deterministic `VehicleTelemetrySnapshot` frames (`RPM = 3500`, `SpeedKmh = 92`, `Gear = 4`) and assert tachometer needle angle, speedometer angle, and digital gear readout match exact mathematical tolerances (`±0.5°`).
- **Phase 5 (DXR Infotainment Offline Guarantee):**
  - Run metadata extraction and `.lrc` synchronization tests in Airplane Mode (zero network) and verify track title, artist, album art, and active lyric line update accurately on seeking.

---

## 3. Mobile Performance Budgets (Android ARM64)

| Metric | Low Tier | Medium Tier (Baseline) | High Tier |
| :--- | :--- | :--- | :--- |
| **Target FPS / Frame Time** | `30 FPS` (`33.3 ms`) | `60 FPS` (`16.6 ms`) | `60 FPS` (`16.6 ms`) |
| **Draw Calls (SetPass / Batches)** | `< 80` | `< 140` | `< 200` |
| **Visible Triangles (Cockpit + World)** | `< 180k` | `< 350k` | `< 550k` |
| **Main-Thread GC Alloc / Frame** | `0 B` in `FixedUpdate` / `Update` | `0 B` | `0 B` |
| **Total RAM Ceiling** | `< 1.2 GB` | `< 1.8 GB` | `< 2.4 GB` |
| **APK / AAB Base Install Size** | `< 150 MB` base + optional biome packs | `< 150 MB` | `< 150 MB` |
