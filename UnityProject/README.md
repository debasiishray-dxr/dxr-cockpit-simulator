# UnityProject — DXR Cockpit Simulator (Phase 0 Scaffold)

This directory contains the **Phase 0 Unity 6 LTS (`6000.0` LTS) + URP 17** architectural scaffold for **DXR Cockpit Simulator**.

## Included in Phase 0
- `ProjectSettings/ProjectVersion.txt` — Pinned Unity 6 LTS target template (`6000.0.48f1`).
- `Packages/manifest.json` — Verified URP 17 (`17.0.4`), Input System (`1.13.1`), uGUI (`2.0.0`), and Test Framework (`1.4.6`).
- `Assets/DXR/Settings/DXR_Android_URP_Profile.json` — Low / Medium / High mobile URP & Android IL2CPP ARM64 quality blueprint.
- `Assets/DXR/Scripts/` — 6 acyclic Assembly Definitions (`.asmdef`) and Phase 0 C# architectural contracts (`DXR.Core`, `DXR.Vehicle`, `DXR.Environment`, `DXR.Infotainment`, `DXR.Input`, `DXR.Audio`).

## Deferred to Phases 1–6 (No Empty Placeholder Files Created)
The following directories will be populated as real assets are authored in Phases 1–6:
- `Assets/DXR/Art/{Vehicles,Cockpit,Environment,Materials,Textures,UI}/`
- `Assets/DXR/Audio/`
- `Assets/DXR/Scenes/`
- `Assets/DXR/Prefabs/`
- `Assets/DXR/Plugins/Android/` (Phase 5 Kotlin Media3 / SAF AAR)

## Opening in Unity Editor
Follow `Documentation/BUILD_GUIDE.md` Section 4 to open `UnityProject/` in Unity Hub (`6000.0` LTS) with Android Build Support (OpenJDK 17, Android SDK 35/36, NDK r27c).
