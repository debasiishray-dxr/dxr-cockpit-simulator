# DXR Cockpit Simulator — Build, Unity Setup & GitHub Workflow Guide

**Studio:** DXR Studios  
**Phase Status:** Phase 0 — Verified Configuration Templates & Build Workflow

---

## 1. Environment Reality & Verification Status (Phase 0)

> **Transparency Notice:** The cloud workspace used to establish Phase 0 is an **Android Gradle / Kotlin / Jetpack Compose** build container (`Java` + `Gradle 9.3.1` + Android SDK 36.1). **Unity Editor (`unity` / `unity-editor`) and `git-lfs` are NOT installed in this cloud container.**
>
> Accordingly, this repository contains:
> - **Verified & Compiled:** The Android Gradle workspace (`app/`) hosting the **DXR Phase 0 Architecture & Visual Reference Console** APK.
> - **Scaffolded & Configured (Awaiting Unity Editor Import):** The complete Unity 6 LTS project folder structure, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`, URP mobile quality presets blueprint, Assembly Definitions (`.asmdef`), and Phase 0 C# architectural contracts under `UnityProject/`.
> - **Not Fabricated:** Binary `.unity` scenes, fake Unity `.meta` GUIDs, and fake Unity APK build claims have intentionally NOT been fabricated. Unity Editor generates deterministic `.meta` files and URP RenderPipelineAssets cleanly on first project open.

---

## 2. Verified Target Toolchain Versions

| Component | Recommended Version | Compatibility Notes |
| :--- | :--- | :--- |
| **Unity Engine** | **Unity 6 LTS (`6000.0` LTS — latest `6000.0.48f1+` patch)** | Official LTS release with native Android API 35/36 support, Render Graph, and 16 KB page alignment support. |
| **Universal Render Pipeline (URP)** | **URP 17 (`com.unity.render-pipelines.universal` `17.0.4`)** | Bundled with Unity 6.0 LTS; enables Render Graph memory aliasing and mobile Vulkan optimizations. |
| **Android NDK** | **NDK r27c (`27.2.12479018`)** | Required by Unity 6 LTS for modern IL2CPP ARM64 compilation and Android 15/16 16 KB ELF page alignment. |
| **Android SDK & Build Tools** | **Compile/Target API 35–36, Build-Tools `36.0.0`, JDK 17** | Install via Unity Hub → *Add Modules → Android Build Support (OpenJDK + Android SDK & NDK Tools)*. |
| **Scripting Backend** | **IL2CPP** (ARM64 `arm64-v8a` mandatory; ARMv7 optional/deprecated for Play) | Required by Google Play and delivers best C# physics/rendering throughput on mobile CPUs. |
| **Graphics API Order** | **1. Vulkan (Primary)** · **2. OpenGL ES 3.2 (Fallback)** | Disable Auto Graphics API and remove deprecated OpenGL ES 3.0. |
| **Minimum Android API** | **Android 10 (API 29)** for Unity 6 production build *(API 24 for Phase 0 Android Companion)* | Ensures modern Vulkan drivers, Scoped Storage / SAF reliability, and Media3 performance. |

---

## 3. URP 17 Mobile Quality Tier Configuration (To Apply in Unity Editor)

When opening `UnityProject/` in Unity 6 LTS, create three URP Pipeline Assets under `Assets/DXR/Settings/URP/`:

| Setting | `URP_Mobile_Low` | `URP_Mobile_Medium` (Default) | `URP_Mobile_High` |
| :--- | :--- | :--- | :--- |
| **Render Path** | Forward+ (or Forward) | Forward+ | Forward+ |
| **Render Graph** | Enabled | Enabled | Enabled |
| **HDR** | Off | On (for emissive cluster & headlights) | On |
| **MSAA** | Disabled | 2x | 4x |
| **Render Scale** | `0.80` | `0.95` | `1.00` |
| **Main Light Shadows** | Hard / Soft Low (`1024px`, 1 Cascade, `35m`) | Soft (`2048px`, 2 Cascades, `60m`) | Soft (`2048px`, 3 Cascades, `90m`) |
| **Additional Lights (Headlights / Streetlights / Cabin)** | Per-Pixel (max 4, shadows off) | Per-Pixel (max 6, headlight shadows on `512px`) | Per-Pixel (max 8, shadows on `1024px`) |
| **SRP Batcher** | Enabled | Enabled | Enabled |
| **Post-Processing** | ACES Tonemapping only | ACES + subtle Bloom (cluster/headlights) | ACES + Bloom + Vignette + Color Grading |
| **Mirror RenderTexture** | `256×128` (30 Hz staggered) | `384×192` (30 Hz staggered) | `512×256` (60 Hz) |
| **Target Frame Rate** | `30 FPS` | `60 FPS` | `60 FPS` |

---

## 4. First-Time Unity Editor Initialization Steps

1. Install **Unity Hub** and **Unity 6 LTS (`6000.0.x`)** with the **Android Build Support** module (OpenJDK 17, Android SDK, NDK r27c).
2. Clone or push this repository (see Section 5 below) and open the `UnityProject/` directory via **Unity Hub → Add project from disk**.
3. Allow Unity Editor to resolve `Packages/manifest.json` and generate initial `.meta` files and `ProjectSettings/*.asset` files.
4. Confirm in **Edit → Project Settings → Editor**:
   - **Asset Serialization Mode:** `Force Text`
   - **Version Control Mode:** `Visible Meta Files`
5. Confirm in **Edit → Project Settings → Player → Android**:
   - **Company Name:** `DXR Studios`
   - **Product Name:** `DXR Cockpit Simulator`
   - **Package Name:** `com.dxrstudios.cockpitsimulator`
   - **Scripting Backend:** `IL2CPP`, **Target Architectures:** `ARM64`
   - **Color Space:** `Linear`
   - **Orientation:** `Landscape Left` + `Landscape Right` (Auto-rotation landscape only)
6. Create the three URP Assets in `Assets/DXR/Settings/URP/` per Section 3 and assign them in **Project Settings → Quality**.
7. Verify zero compilation errors across all 6 `DXR.*` `.asmdef` assemblies in the Unity Console.
8. Run a Phase 0 empty-scene smoke build (`File → Build Profiles → Android → Build`) to validate SDK/NDK/IL2CPP toolchain health before starting Phase 1.

---

## 5. GitHub Integration & Git LFS Workflow

### Current Repository Status (Inspected in Phase 0)
- **Git Initialized:** No (`.git` directory is not present in the cloud workspace).
- **Connected GitHub Remote:** None detected (`git remote -v` returned not a git repository).
- **Direct GitHub Push Access:** Unavailable from this cloud build container.

### Exact Commands to Initialize & Push to GitHub Locally

```bash
# 1. Initialize Git and Git LFS in the project root
git init
git lfs install

# 2. Verify .gitattributes and .gitignore are active
git status

# 3. Create initial Phase 0 foundation commit
git add .
git commit -m "chore(phase-0): establish DXR Cockpit Simulator foundation, docs, and Unity 6 scaffold"

# 4. Connect to your DXR Studios GitHub repository
git branch -M main
git remote add origin https://github.com/<your-org-or-user>/dxr-cockpit-simulator.git
git push -u origin main
```

### Branching & Commit Conventions
- `main`: Always buildable release-candidate state.
- `develop`: Active integration branch.
- `feat/phase-<N>-<topic>`: Short-lived feature branches (e.g., `feat/phase-1-rhd-cockpit-blockout`).
- **Secrets Security:** NEVER commit `.keystore`, `.jks`, `.env`, signing passwords, or API tokens. Root `.gitignore` already blocks all keystore and `.env` files.
