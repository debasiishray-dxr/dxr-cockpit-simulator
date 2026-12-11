# DXR Cockpit Simulator — Phase 1 Local Unity Validation Runbook

**Status:** Ready for local Unity 6 LTS Editor execution. Local Unity validation has **NOT** been executed in the cloud container.  
**Phase Boundary:** Phase 1 ONLY (3D RHD Cockpit Blockout, PBR Materials, Driver Camera, Real-Time Right Mirror). Do not start Phase 2 until all checks below pass.

---

## 1. Exact Unity 6 LTS Version & Required Modules

- **Unity Version:** **Unity `6000.0.48f1`** (Unity 6.0 LTS — pinned in `UnityProject/ProjectSettings/ProjectVersion.txt`; any newer `6000.0.x` LTS patch is compatible if upgraded cleanly in Unity Hub).
- **Required Unity Hub Modules:**
  1. **Android Build Support** (parent module)
  2. **OpenJDK** (JDK 17 — bundled with Android Build Support)
  3. **Android SDK & NDK Tools** (Android SDK API 35/36, Build-Tools `36.0.0`, **NDK r27c / `27.2.12479018`**)
- **Resolved Unity Packages (`UnityProject/Packages/manifest.json`):**
  - `com.unity.render-pipelines.universal` `17.0.4` (URP 17)
  - `com.unity.inputsystem` `1.13.1`
  - `com.unity.ugui` `2.0.0`
  - `com.unity.test-framework` `1.4.6`

---

## 2. Step-by-Step: Open Project & Generate/Locate Phase 1 Scene

> **Important:** `DXR_Phase1_CockpitVerification.unity` is intentionally **not** pre-committed as a hand-crafted YAML file so Unity Editor natively generates valid `.meta` GUIDs and URP asset references. You generate it deterministically in 1 click using our Phase 1 Editor tool.

1. Ensure Git LFS is active before opening:
   ```bash
   git lfs install
   git lfs pull
   ```
2. Open **Unity Hub → Projects → Add → Add project from disk** and select the **`UnityProject/`** folder (NOT the repository root).
3. Select **Unity `6000.0.48f1`** (or your installed `6000.0.x` LTS) and open the project. Wait for UPM package resolution and initial `.meta` generation to finish.
4. Open **Window → General → Console** and verify **0 red compiler errors** across all 9 `DXR.*` assemblies.
5. In the Unity top menu bar, click:
   - **`DXR → Phase 1 → Configure Android ARM64 + URP Settings`**
   - **`DXR → Phase 1 → Generate RHD Cockpit Verification Scene`**
6. Locate the newly generated Phase 1 scene in the Project window at:
   - **`Assets/DXR/Scenes/DXR_Phase1_CockpitVerification.unity`**
   *(Also automatically added to **File → Build Profiles / Build Settings** at index `0`.)*
7. Click **`DXR → Phase 1 → Validate Active Cockpit Scene`** and check the Console for `PASS: RHD Cockpit validated (...)`.
8. *(Optional URP Pipeline Asset Check)*: Verify **Edit → Project Settings → Graphics** and **Quality** have a **Universal Render Pipeline Asset** assigned (if Unity opened with no default URP asset, create one via *Right-click `Assets/DXR/Settings/` → Create → Rendering → URP Asset (with Universal Renderer)* and assign it under *Project Settings → Graphics → Default Render Pipeline*).

---

## 3. Exact EditMode Tests to Run & Expected Results

Open **Window → General → Test Runner**, switch to the **EditMode** tab, expand **`DXR.Cockpit.Tests.EditMode.dll → DXR.Cockpit.Tests.EditMode → Phase1CockpitFoundationTests`**, and click **Run All**.

| # | Exact Test Method Name | Expected Result |
| :-: | :--- | :--- |
| 1 | `CockpitHierarchy_ContainsAllRequiredRhdAssembliesAndPassesValidation` | **PASS** — All 8 sub-assemblies exist, `ValidateIntegrity().IsValid == true`, `0` renderers missing materials. |
| 2 | `SteeringWheel_IsRightHandDriveWithUnbrandedHubAndValidRotationPivot` | **PASS** — Steering wheel sits at `X > 0.25m` (RHD), `SteeringPivot` rotates cleanly to `180°` and clamps at `±450°` (900° lock-to-lock), unbranded hub exists. |
| 3 | `ManualShifter_RepresentsAllSevenHPatternPositionsAndThreePedals` | **PASS** — Exactly 7 H-pattern gear slot markers (`R, N, 1–5`), lever tilts cleanly for every `ManualGearPosition`, and footwell pedals order left-to-right (`Clutch < Brake < Accelerator`). |
| 4 | `PbrMaterials_HavePhysicallySensibleMetallicSmoothnessAndLowEmission` | **PASS** — Leathers have `Metallic == 0`, metallic trims have `Metallic > 0.75`, piano black has `Smoothness > 0.85`, OLED emission max channel `<= 0.15`. |
| 5 | `DriverCameraRig_EnforcesRhdPositionFovClampAndSafeSeatBounds` | **PASS** — RHD `X > 0.25m`, `ValidateNoClipping() == true`, FOV clamps cleanly to `[45°, 75°]`, extreme seat offsets clamp inside safe cabin bounds. |
| 6 | `RightSideMirror_UsesGenuineCameraRenderTextureAndQualityScaling` | **PASS** — Live `MirrorCamera.targetTexture == TargetRenderTexture`, horizontal flip enabled, scales to `256×128 @ 15 Hz` (Low) and `512×256 @ 60 Hz` (High). |
| 7 | `CockpitPolygonBudget_StaysWellWithinAndroidMobileEnvelope` | **PASS** — Real 3D cockpit triangle count is `> 500` and `< 35,000` (Low-tier ARM64 budget). |
| 8 | `HighwayVerificationEnvironment_ExistsAheadAndBehindForWindshieldAndMirror` | **PASS** — `Highway_AsphaltDeck`, `Highway_Guardrail_Right`, and directional sun light exist for windshield and mirror verification. |
| 9 | `AndroidConfigurationBlueprint_SpecifiesArm64Il2CppAndVulkan` | **PASS** — `Assets/DXR/Settings/DXR_Android_URP_Profile.json` validates `IL2CPP`, `ARM64`, `Vulkan`, and `URP_Mobile_Low/Medium/High`. |

---

## 4. Build & Install the Android ARM64 Version

1. Open **File → Build Profiles** (Unity 6) and select **Android** → click **Switch Platform** (wait for asset reimport).
2. Confirm **`Assets/DXR/Scenes/DXR_Phase1_CockpitVerification.unity`** is checked in **Scene List**.
3. Open **Player Settings → Android** and confirm (`DXR → Phase 1 → Configure Android ARM64 + URP Settings` sets these automatically):
   - **Package Name:** `com.dxrstudios.cockpitsimulator`
   - **Scripting Backend:** `IL2CPP`
   - **Target Architectures:** `ARM64` checked (`ARMv7` unchecked)
   - **Graphics APIs:** `Vulkan` first, `OpenGLES3` second (`Auto Graphics API` unchecked)
   - **Color Space:** `Linear`
   - **Orientation:** `Auto Rotation` with only `Landscape Left` + `Landscape Right` enabled
   - **Minimum API Level:** `Android 10.0 (API 29)` · **Target API Level:** `Automatic (highest installed — API 35/36)`
4. Click **Build** (or **Build And Run** with a USB-debugging Android ARM64 phone connected) and save the APK inside `UnityProject/Builds/DXR_Cockpit_Phase1_ARM64.apk` *(ignored by `.gitignore`)*.
5. To install manually via ADB:
   ```bash
   adb devices
   adb install -r UnityProject/Builds/DXR_Cockpit_Phase1_ARM64.apk
   ```

---

## 5. Verify Driver Camera & Live RenderTexture Right Mirror

### Driver Camera Verification (Game View in `19.5:9` or `16:9` Landscape + Android Device)
1. Press **Play** in Unity Editor with the Game view aspect set to **16:9 Landscape** or **20:9 Mobile Landscape**.
2. Confirm all of the following are simultaneously framed with **zero clipping**:
   - Right-hand steering wheel (`02_SteeringAssembly_RHD`) directly in front of the driver with unbranded central hub.
   - Dual-dial instrument cluster housing visible through the steering wheel upper arc.
   - Panoramic infotainment OLED display housing to the left on the wide dashboard.
   - Piano-black center console & manual H-pattern shifter (`03_CenterConsoleAndFootwell`) in the lower-left peripheral view.
   - Front windshield revealing the straight multi-lane highway, guardrails, and distant horizon ridge.
   - Right A-pillar, right door armrest/switches, and right wing mirror on the right side.
3. Select `07_DriverCameraRig_RHD` in the Inspector and test runtime seat adjustment / FOV slider (`45°–75°`) — confirm the camera never clips into the steering rim, roof header, or A-pillar.

### Live RenderTexture Mirror Verification
1. In the Hierarchy, select `DXR_RHD_Cockpit → 06_RightSideWingMirror → Mirror_ReflectiveGlassSurface`.
2. Verify in the Inspector that `RightSideMirrorRenderer` has:
   - `Mirror Camera` = `Mirror_RealTimeCamera`
   - `Target Render Texture` = `RT_DXR_RightSideMirror` (non-null)
   - `Is Horizontal Flip Enabled` = `true`
3. While in **Play Mode**, open the **Scene** view alongside **Game** view and move a temporary test Cube behind the right side of the car (`X ≈ +4.5, Y ≈ 1.0, Z ≈ -15`):
   - **Expected:** The test Cube immediately appears live inside the right wing mirror reflection on the correct mirrored side, moving in real time at the configured tier refresh rate (`15/30/60 Hz`).
   - Delete the temporary test Cube before saving.
4. Inspect **Window → Analysis → Profiler** (or on-device) while toggling `CockpitRig → ActiveQualityTier` between `Low` (`256×128 @ 15 Hz`), `Medium` (`384×192 @ 30 Hz`), and `High` (`512×256 @ 60 Hz`) to confirm mirror resolution and render frequency change cleanly without memory leaks.

---

## 6. Git Hygiene Check (`.gitignore` & `.gitattributes`)

Before committing after local Unity validation, run:
```bash
git status
git lfs status
```
Confirm **NONE** of these generated folders or large outputs appear as untracked/staged:
- `UnityProject/Library/`, `UnityProject/Temp/`, `UnityProject/Obj/`, `UnityProject/.utmp/`, `UnityProject/Bee/`, `UnityProject/Logs/`, `UnityProject/UserSettings/`, `UnityProject/Builds/`, `*.apk`, `*.aab`, `*.symbols.zip`, `*.csproj`, `*.sln`.
Confirm these **DO** get tracked cleanly:
- `UnityProject/Assets/DXR/**` (including Unity-generated `.meta` files, `.unity` scene, `.mat` files, `.renderTexture` YAML, `.asset` configs).
- `UnityProject/ProjectSettings/**` and `UnityProject/Packages/manifest.json` + `packages-lock.json`.
