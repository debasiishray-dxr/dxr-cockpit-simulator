// DXR Cockpit Simulator — Phase 1 Deterministic 3D RHD Cockpit & Highway Verification Builder
// Constructs an original, modular 3D Right-Hand-Drive cockpit with URP PBR materials, DriverCameraRig,
// real-time RenderTexture Right Wing Mirror, and basic highway verification track.

using System;
using System.Collections.Generic;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    public sealed class CockpitBuildResult
    {
        public GameObject CockpitRoot;
        public CockpitRig CockpitRig;
        public GameObject EnvironmentRoot;
        public Light PrimarySunLight;
    }

    /// <summary>
    /// Deterministically constructs the Phase 1 3D RHD cockpit hierarchy and basic exterior highway verification setup.
    /// Usable both from Unity Editor automation menus and EditMode automated unit tests.
    /// </summary>
    public static class CockpitHierarchyBuilder
    {
        /// <summary>
        /// Builds the complete Phase 1 scene hierarchy: 3D RHD Cockpit + Driver Camera + Real-Time Mirror + Basic Highway.
        /// </summary>
        public static CockpitBuildResult BuildCompletePhase1Setup(
            CockpitMaterialCatalog materialCatalog = null,
            CockpitQualityConfig qualityConfig = null,
            Func<CockpitMaterialKind, Material> materialResolver = null,
            RenderTexture externalMirrorRenderTexture = null,
            CockpitQualityTier initialTier = CockpitQualityTier.Medium)
        {
            CockpitMaterialCatalog catalog = materialCatalog != null
                ? materialCatalog
                : CockpitMaterialCatalog.CreateRuntimeDefaults();
            catalog.EnsureDefaultSpecs();

            CockpitQualityConfig quality = qualityConfig != null
                ? qualityConfig
                : CockpitQualityConfig.CreateRuntimeDefaults();

            CockpitTierProfile tierProfile = quality.GetProfile(initialTier);
            Func<CockpitMaterialKind, Material> resolveMat = materialResolver != null
                ? materialResolver
                : kind => catalog.GetOrCreateMaterial(kind, tierProfile.EnablePianoBlackClearCoat);

            // 1. Cockpit Root
            var cockpitRoot = new GameObject("DXR_RHD_Cockpit");
            var cockpitRig = cockpitRoot.AddComponent<CockpitRig>();

            // 2. Sub-Assemblies
            DashboardAssembly dashboard = BuildDashboardAssembly(cockpitRoot.transform, resolveMat);
            SteeringWheelVisual steering = BuildSteeringAssembly(cockpitRoot.transform, resolveMat);
            ManualShifterVisual shifter = BuildCenterConsoleAndFootwell(cockpitRoot.transform, resolveMat);
            Transform interiorSeatsAndDoors = InteriorCabinBuilder.BuildSeatsDoorsAndCabinShell(cockpitRoot.transform, resolveMat);
            Transform windshieldAndGlass = InteriorCabinBuilder.BuildWindshieldAndWindows(cockpitRoot.transform, resolveMat);
            RightSideMirrorRenderer rightMirror = BuildRightSideWingMirror(
                cockpitRoot.transform, resolveMat, quality, externalMirrorRenderTexture, initialTier);
            DriverCameraRig driverCamera = BuildDriverCameraRig(cockpitRoot.transform);
            Transform cabinLighting = BuildCabinLighting(cockpitRoot.transform);

            cockpitRig.Initialize(
                catalog,
                quality,
                dashboard,
                steering,
                shifter,
                driverCamera,
                rightMirror,
                interiorSeatsAndDoors,
                windshieldAndGlass,
                cabinLighting);

            // 3. Basic Highway Verification Environment (visible through front windshield & right mirror)
            GameObject envRoot = HighwayVerificationBuilder.BuildBasicHighwayTrack(resolveMat, out Light sunLight);

            // Render initial mirror frame when running in Editor/Runtime
            rightMirror.RenderImmediate();

            DxrLogger.Info(DxrLogCategory.Cockpit,
                $"Built Phase 1 3D RHD Cockpit ({cockpitRig.CalculateTriangleCount()} triangles) and basic highway verification track.");

            return new CockpitBuildResult
            {
                CockpitRoot = cockpitRoot,
                CockpitRig = cockpitRig,
                EnvironmentRoot = envRoot,
                PrimarySunLight = sunLight
            };
        }

        private static DashboardAssembly BuildDashboardAssembly(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat)
        {
            var root = CreateChild("01_DashboardAssembly", parent);
            var dashboard = root.AddComponent<DashboardAssembly>();

            Material obsidian = mat(CockpitMaterialKind.MatteObsidianLeather);
            Material cognac = mat(CockpitMaterialKind.PerforatedCognacLeather);
            Material gunmetal = mat(CockpitMaterialKind.BrushedDarkGunmetal);
            Material silver = mat(CockpitMaterialKind.SatinMachinedSilver);
            Material piano = mat(CockpitMaterialKind.GlossyPianoBlack);
            Material oled = mat(CockpitMaterialKind.AntiGlareOledGlass);

            // Upper Matte Obsidian Dashboard Cowl
            GameObject upperDash = CockpitMeshPrimitives.CreateBoxPart(
                "Dash_UpperObsidianCowl", root.transform,
                new Vector3(0.0f, 0.875f, 0.64f), new Vector3(4f, 0f, 0f), new Vector3(1.52f, 0.11f, 0.46f), obsidian);

            // Upper Windshield Defroster Vent Grille
            CockpitMeshPrimitives.CreateBoxPart(
                "Dash_DefrosterVentGrille", root.transform,
                new Vector3(0.0f, 0.935f, 0.72f), new Vector3(4f, 0f, 0f), new Vector3(0.56f, 0.012f, 0.10f), gunmetal);

            // Brushed Dark Gunmetal Horizontal Trim Band
            GameObject gunmetalTrim = CockpitMeshPrimitives.CreateBoxPart(
                "Dash_BrushedGunmetalTrim", root.transform,
                new Vector3(0.0f, 0.785f, 0.415f), Vector3.zero, new Vector3(1.50f, 0.045f, 0.055f), gunmetal);

            // Lower Cognac Leather Dashboard Bolsters
            CockpitMeshPrimitives.CreateBoxPart(
                "Dash_LowerCognacTrimLeft", root.transform,
                new Vector3(-0.42f, 0.65f, 0.48f), new Vector3(-8f, 0f, 0f), new Vector3(0.66f, 0.22f, 0.18f), cognac);
            CockpitMeshPrimitives.CreateBoxPart(
                "Dash_LowerCognacTrimRight", root.transform,
                new Vector3(0.42f, 0.65f, 0.48f), new Vector3(-8f, 0f, 0f), new Vector3(0.66f, 0.22f, 0.18f), cognac);

            // Panoramic Infotainment Display Housing (Center-Left, subtly angled toward RHD driver)
            GameObject infoHousing = CreateChild("Dash_PanoramicInfotainmentHousing", root.transform);
            infoHousing.transform.localPosition = new Vector3(-0.12f, 0.945f, 0.50f);
            infoHousing.transform.localEulerAngles = new Vector3(-5f, 6f, 0f);

            CockpitMeshPrimitives.CreateBoxPart(
                "Infotainment_BezelFrame", infoHousing.transform,
                Vector3.zero, Vector3.zero, new Vector3(0.50f, 0.185f, 0.028f), piano);
            CockpitMeshPrimitives.CreateBoxPart(
                "Infotainment_SilverAccentStrip", infoHousing.transform,
                new Vector3(0f, -0.095f, -0.008f), Vector3.zero, new Vector3(0.50f, 0.010f, 0.022f), silver);
            GameObject infoGlass = CockpitMeshPrimitives.CreateBoxPart(
                "Infotainment_OledDisplayGlass", infoHousing.transform,
                new Vector3(0f, 0f, -0.015f), Vector3.zero, new Vector3(0.475f, 0.162f, 0.004f), oled);

            // Dual-Dial Instrument Cluster Housing (Directly behind RHD Steering Wheel at X = +0.36m)
            GameObject clusterHousing = CreateChild("Dash_InstrumentClusterHousing", root.transform);
            clusterHousing.transform.localPosition = new Vector3(0.36f, 0.94f, 0.54f);
            clusterHousing.transform.localEulerAngles = new Vector3(-7f, 0f, 0f);

            CockpitMeshPrimitives.CreateBoxPart(
                "Cluster_HoodVisor", clusterHousing.transform,
                new Vector3(0f, 0.092f, -0.025f), new Vector3(4f, 0f, 0f), new Vector3(0.37f, 0.018f, 0.11f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cluster_BackplateGlass", clusterHousing.transform,
                new Vector3(0f, 0f, 0.005f), Vector3.zero, new Vector3(0.35f, 0.168f, 0.012f), oled);

            Mesh dialRingMesh = CockpitMeshPrimitives.CreateDialBezelRingMesh();
            GameObject tachBezel = CockpitMeshPrimitives.CreateCustomMeshPart(
                "Cluster_TachometerDialBezel", clusterHousing.transform, dialRingMesh,
                new Vector3(-0.098f, 0.002f, -0.005f), Vector3.zero, Vector3.one, silver);
            GameObject speedBezel = CockpitMeshPrimitives.CreateCustomMeshPart(
                "Cluster_SpeedometerDialBezel", clusterHousing.transform, dialRingMesh,
                new Vector3(0.098f, 0.002f, -0.005f), Vector3.zero, Vector3.one, silver);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cluster_CenterTelemetryWindow", clusterHousing.transform,
                new Vector3(0f, 0.002f, -0.003f), Vector3.zero, new Vector3(0.072f, 0.115f, 0.004f), piano);

            // Central & Side Air Vents
            CockpitMeshPrimitives.CreateBoxPart(
                "Dash_CenterAirVentLouvers", root.transform,
                new Vector3(-0.08f, 0.785f, 0.39f), Vector3.zero, new Vector3(0.46f, 0.030f, 0.024f), piano);
            CockpitMeshPrimitives.CreateBoxPart(
                "Dash_RightSideAirVent", root.transform,
                new Vector3(0.64f, 0.785f, 0.40f), Vector3.zero, new Vector3(0.14f, 0.032f, 0.028f), piano);

            // Functional Physical Switch Placeholders
            var switchesRoot = CreateChild("Dash_PhysicalSwitches", root.transform);
            var switches = new List<Transform>
            {
                CockpitMeshPrimitives.CreateBoxPart(
                    "Switch_HazardButton", switchesRoot.transform,
                    new Vector3(-0.08f, 0.785f, 0.376f), Vector3.zero, new Vector3(0.032f, 0.022f, 0.012f), silver).transform,
                CockpitMeshPrimitives.CreateBoxPart(
                    "Switch_DualZoneClimatePanel", switchesRoot.transform,
                    new Vector3(-0.08f, 0.715f, 0.395f), new Vector3(-14f, 0f, 0f), new Vector3(0.36f, 0.055f, 0.022f), piano).transform,
                CockpitMeshPrimitives.CreateCylinderPart(
                    "Switch_IgnitionStartButton", switchesRoot.transform,
                    new Vector3(0.18f, 0.745f, 0.40f), new Vector3(90f, 0f, 0f), new Vector3(0.028f, 0.010f, 0.028f), silver).transform,
                CockpitMeshPrimitives.CreateCylinderPart(
                    "Switch_HeadlightRotaryDial", switchesRoot.transform,
                    new Vector3(0.58f, 0.71f, 0.41f), new Vector3(90f, 0f, 0f), new Vector3(0.036f, 0.014f, 0.036f), gunmetal).transform,
                CockpitMeshPrimitives.CreateCylinderPart(
                    "Stalk_WiperControl", switchesRoot.transform,
                    new Vector3(0.24f, 0.82f, 0.42f), new Vector3(0f, 0f, 82f), new Vector3(0.014f, 0.075f, 0.014f), obsidian).transform,
                CockpitMeshPrimitives.CreateCylinderPart(
                    "Stalk_IndicatorLightControl", switchesRoot.transform,
                    new Vector3(0.48f, 0.82f, 0.42f), new Vector3(0f, 0f, -82f), new Vector3(0.014f, 0.075f, 0.014f), obsidian).transform
            };

            dashboard.Initialize(
                upperDash.transform,
                gunmetalTrim.transform,
                infoHousing.transform,
                infoGlass.transform,
                clusterHousing.transform,
                tachBezel.transform,
                speedBezel.transform,
                switches);

            return dashboard;
        }

        private static SteeringWheelVisual BuildSteeringAssembly(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat)
        {
            // Right-Hand-Drive steering column positioned at X = +0.36m
            var root = CreateChild("02_SteeringAssembly_RHD", parent);
            root.transform.localPosition = new Vector3(0.36f, 0.805f, 0.34f);
            root.transform.localEulerAngles = new Vector3(19f, 0f, 0f);

            var steeringVisual = root.AddComponent<SteeringWheelVisual>();

            Material obsidian = mat(CockpitMaterialKind.MatteObsidianLeather);
            Material silver = mat(CockpitMaterialKind.SatinMachinedSilver);
            Material piano = mat(CockpitMaterialKind.GlossyPianoBlack);

            // Steering Column Shroud extending forward into the dashboard
            var columnPivot = CreateChild("SteeringColumnPivot", root.transform);
            CockpitMeshPrimitives.CreateCylinderPart(
                "SteeringColumn_Shaft", columnPivot.transform,
                new Vector3(0f, 0f, 0.12f), new Vector3(90f, 0f, 0f), new Vector3(0.078f, 0.11f, 0.078f), obsidian);

            // Dedicated Steering Wheel Pivot (rotates cleanly around local Z axis)
            var wheelPivot = CreateChild("SteeringWheelPivot", columnPivot.transform);

            // Original 3D Torus Rim with subtle sport flat-bottom profile
            Mesh rimMesh = CockpitMeshPrimitives.CreateSteeringRimMesh();
            CockpitMeshPrimitives.CreateCustomMeshPart(
                "SteeringWheel_Rim", wheelPivot.transform, rimMesh,
                Vector3.zero, Vector3.zero, Vector3.one, obsidian);

            // Clean, Unbranded Central Hub (Zero OEM logos)
            var hubRoot = CreateChild("SteeringWheel_UnbrandedHub", wheelPivot.transform);
            CockpitMeshPrimitives.CreateCylinderPart(
                "Hub_CoreLeather", hubRoot.transform,
                new Vector3(0f, -0.008f, 0.008f), new Vector3(90f, 0f, 0f), new Vector3(0.118f, 0.024f, 0.118f), obsidian);
            Mesh hubRingMesh = CockpitMeshPrimitives.CreateDialBezelRingMesh(0.036f, 0.003f, 24, 8);
            CockpitMeshPrimitives.CreateCustomMeshPart(
                "Hub_CleanMetallicRing", hubRoot.transform, hubRingMesh,
                new Vector3(0f, -0.005f, -0.017f), Vector3.zero, Vector3.one, silver);

            // Satin Machined Silver Spokes (Left, Right, and Split-V Bottom Spoke)
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_LeftMetallic", wheelPivot.transform,
                new Vector3(-0.105f, -0.004f, 0.008f), new Vector3(0f, 0f, -4f), new Vector3(0.125f, 0.034f, 0.018f), silver);
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_RightMetallic", wheelPivot.transform,
                new Vector3(0.105f, -0.004f, 0.008f), new Vector3(0f, 0f, 4f), new Vector3(0.125f, 0.034f, 0.018f), silver);

            // Split-V Bottom Satin Spoke matching Reference Image 2
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_BottomLeftMetallic", wheelPivot.transform,
                new Vector3(-0.026f, -0.095f, 0.008f), new Vector3(0f, 0f, 10f), new Vector3(0.018f, 0.115f, 0.016f), silver);
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_BottomRightMetallic", wheelPivot.transform,
                new Vector3(0.026f, -0.095f, 0.008f), new Vector3(0f, 0f, -10f), new Vector3(0.018f, 0.115f, 0.016f), silver);

            // Multi-Function Thumb Switch Pods on Left & Right Spokes
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_LeftThumbSwitchPod", wheelPivot.transform,
                new Vector3(-0.108f, -0.004f, -0.003f), Vector3.zero, new Vector3(0.056f, 0.028f, 0.012f), piano);
            CockpitMeshPrimitives.CreateBoxPart(
                "Spoke_RightThumbSwitchPod", wheelPivot.transform,
                new Vector3(0.108f, -0.004f, -0.003f), Vector3.zero, new Vector3(0.056f, 0.028f, 0.012f), piano);

            steeringVisual.Initialize(columnPivot.transform, wheelPivot.transform, hubRoot.transform);
            return steeringVisual;
        }

        private static ManualShifterVisual BuildCenterConsoleAndFootwell(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat)
        {
            var root = CreateChild("03_CenterConsoleAndFootwell", parent);
            var shifterVisual = root.AddComponent<ManualShifterVisual>();

            Material obsidian = mat(CockpitMaterialKind.MatteObsidianLeather);
            Material cognac = mat(CockpitMaterialKind.PerforatedCognacLeather);
            Material gunmetal = mat(CockpitMaterialKind.BrushedDarkGunmetal);
            Material silver = mat(CockpitMaterialKind.SatinMachinedSilver);
            Material piano = mat(CockpitMaterialKind.GlossyPianoBlack);

            // Center Tunnel Structural Base & Cognac Leather Armrest
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_TunnelStructure", root.transform,
                new Vector3(0.0f, 0.34f, 0.10f), Vector3.zero, new Vector3(0.34f, 0.34f, 1.02f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_CognacSideTrimLeft", root.transform,
                new Vector3(-0.175f, 0.42f, 0.14f), Vector3.zero, new Vector3(0.03f, 0.18f, 0.74f), cognac);
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_CognacSideTrimRight", root.transform,
                new Vector3(0.175f, 0.42f, 0.14f), Vector3.zero, new Vector3(0.03f, 0.18f, 0.74f), cognac);
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_CognacArmrest", root.transform,
                new Vector3(0.0f, 0.56f, -0.25f), Vector3.zero, new Vector3(0.31f, 0.08f, 0.38f), cognac);

            // Glossy Piano Black Center Console Surround
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_PianoBlackSurround", root.transform,
                new Vector3(0.0f, 0.52f, 0.24f), new Vector3(7f, 0f, 0f), new Vector3(0.28f, 0.025f, 0.54f), piano);
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_SilverTrimLeft", root.transform,
                new Vector3(-0.145f, 0.532f, 0.24f), new Vector3(7f, 0f, 0f), new Vector3(0.012f, 0.014f, 0.54f), silver);
            CockpitMeshPrimitives.CreateBoxPart(
                "Console_SilverTrimRight", root.transform,
                new Vector3(0.145f, 0.532f, 0.24f), new Vector3(7f, 0f, 0f), new Vector3(0.012f, 0.014f, 0.54f), silver);

            // Rotary Infotainment Dial (retained from DXR luxury console identity)
            CockpitMeshPrimitives.CreateCylinderPart(
                "Console_InfotainmentRotaryDial", root.transform,
                new Vector3(-0.075f, 0.555f, 0.31f), new Vector3(7f, 0f, 0f), new Vector3(0.056f, 0.016f, 0.056f), silver);

            // Original Manual H-Pattern Shifter Assembly (R, N, 1, 2, 3, 4, 5)
            var shifterAssembly = CreateChild("Console_ManualHPatternShifter", root.transform);
            shifterAssembly.transform.localPosition = new Vector3(0.045f, 0.535f, 0.19f);
            shifterAssembly.transform.localEulerAngles = new Vector3(7f, 0f, 0f);

            // Recessed Brushed Gunmetal H-Gate Plate with Geometric Gate Channels
            GameObject gatePlate = CockpitMeshPrimitives.CreateBoxPart(
                "Shifter_HGatePlate", shifterAssembly.transform,
                Vector3.zero, Vector3.zero, new Vector3(0.115f, 0.010f, 0.125f), gunmetal);

            // Physical H-Pattern Channel Grooves (3 longitudinal gates + central Neutral bridge)
            CockpitMeshPrimitives.CreateBoxPart("GateChannel_1_2", gatePlate.transform,
                new Vector3(-0.28f, 0.55f, 0f), Vector3.zero, new Vector3(0.08f, 0.25f, 0.74f), piano);
            CockpitMeshPrimitives.CreateBoxPart("GateChannel_3_4", gatePlate.transform,
                new Vector3(0.00f, 0.55f, 0f), Vector3.zero, new Vector3(0.08f, 0.25f, 0.74f), piano);
            CockpitMeshPrimitives.CreateBoxPart("GateChannel_5_R", gatePlate.transform,
                new Vector3(0.28f, 0.55f, 0f), Vector3.zero, new Vector3(0.08f, 0.25f, 0.74f), piano);
            CockpitMeshPrimitives.CreateBoxPart("GateChannel_NeutralBridge", gatePlate.transform,
                new Vector3(0.00f, 0.55f, 0f), Vector3.zero, new Vector3(0.64f, 0.25f, 0.10f), piano);

            // 7 Explicit Geometric Slot Markers: Reverse, Neutral, 1st, 2nd, 3rd, 4th, 5th
            var slotMarkers = new List<Transform>
            {
                CreateGearSlotMarker("GearSlot_1st", shifterAssembly.transform, new Vector3(-0.032f, 0.008f, 0.044f), silver),
                CreateGearSlotMarker("GearSlot_2nd", shifterAssembly.transform, new Vector3(-0.032f, 0.008f, -0.044f), silver),
                CreateGearSlotMarker("GearSlot_3rd", shifterAssembly.transform, new Vector3(0.000f, 0.008f, 0.044f), silver),
                CreateGearSlotMarker("GearSlot_4th", shifterAssembly.transform, new Vector3(0.000f, 0.008f, -0.044f), silver),
                CreateGearSlotMarker("GearSlot_5th", shifterAssembly.transform, new Vector3(0.032f, 0.008f, 0.044f), silver),
                CreateGearSlotMarker("GearSlot_Reverse", shifterAssembly.transform, new Vector3(0.032f, 0.008f, -0.044f), silver),
                CreateGearSlotMarker("GearSlot_Neutral", shifterAssembly.transform, new Vector3(0.000f, 0.008f, 0.000f), silver)
            };

            // Manual Shift Lever Pivot, Leather Boot, Metallic Stalk & Sculpted Shift Knob
            var leverPivot = CreateChild("Shifter_LeverPivot", shifterAssembly.transform);
            leverPivot.transform.localPosition = new Vector3(0f, 0.006f, 0f);

            CockpitMeshPrimitives.CreateCylinderPart(
                "Shifter_LeatherBootBase", leverPivot.transform,
                new Vector3(0f, 0.032f, 0f), Vector3.zero, new Vector3(0.052f, 0.032f, 0.052f), obsidian);
            CockpitMeshPrimitives.CreateCylinderPart(
                "Shifter_MetallicShaft", leverPivot.transform,
                new Vector3(0f, 0.095f, 0f), Vector3.zero, new Vector3(0.014f, 0.060f, 0.014f), silver);

            GameObject knob = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            knob.name = "Shifter_ShiftKnob";
            knob.transform.SetParent(leverPivot.transform, false);
            knob.transform.localPosition = new Vector3(0f, 0.165f, 0f);
            knob.transform.localScale = new Vector3(0.046f, 0.052f, 0.046f);
            knob.GetComponent<MeshRenderer>().sharedMaterial = obsidian;
            RemoveColliderSafe(knob);

            CockpitMeshPrimitives.CreateCylinderPart(
                "Shifter_KnobCapRing", knob.transform,
                new Vector3(0f, 0.45f, 0f), Vector3.zero, new Vector3(0.68f, 0.10f, 0.68f), silver);

            // Three-Pedal RHD Footwell Assembly (Left-to-Right under X = +0.36m driver side: Clutch, Brake, Accelerator)
            var footwell = CreateChild("Footwell_ThreePedalAssembly_RHD", root.transform);
            footwell.transform.localPosition = new Vector3(0.36f, 0.20f, 0.65f);

            Transform clutchPedal = BuildPedal("Pedal_Clutch", footwell.transform, new Vector3(-0.125f, 0.02f, 0.0f), new Vector3(0.062f, 0.088f, 0.014f), silver, obsidian);
            Transform brakePedal = BuildPedal("Pedal_Brake", footwell.transform, new Vector3(0.000f, 0.02f, 0.0f), new Vector3(0.072f, 0.088f, 0.014f), silver, obsidian);
            Transform acceleratorPedal = BuildPedal("Pedal_Accelerator", footwell.transform, new Vector3(0.120f, 0.00f, 0.025f), new Vector3(0.052f, 0.135f, 0.014f), silver, obsidian);

            shifterVisual.Initialize(
                leverPivot.transform,
                gatePlate.transform,
                slotMarkers,
                clutchPedal,
                brakePedal,
                acceleratorPedal);

            return shifterVisual;
        }

        private static RightSideMirrorRenderer BuildRightSideWingMirror(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat,
            CockpitQualityConfig qualityConfig,
            RenderTexture externalRenderTexture,
            CockpitQualityTier initialTier)
        {
            var mirrorRoot = CreateChild("06_RightSideWingMirror", parent);
            // Mounted externally on right door shoulder, visible in driver's right peripheral view
            mirrorRoot.transform.localPosition = new Vector3(0.92f, 0.94f, 0.56f);
            mirrorRoot.transform.localEulerAngles = new Vector3(0f, -16f, 0f);

            var mirrorRenderer = mirrorRoot.AddComponent<RightSideMirrorRenderer>();

            Material bodyTrim = mat(CockpitMaterialKind.ExteriorBodyTrim);
            Material obsidian = mat(CockpitMaterialKind.MatteObsidianLeather);
            Material mirrorSurfaceMat = mat(CockpitMaterialKind.RightMirrorSurface);

            // Aerodynamic Wing Mirror Stalk & Outer Shell
            CockpitMeshPrimitives.CreateBoxPart(
                "Mirror_MountStalk", mirrorRoot.transform,
                new Vector3(-0.11f, -0.025f, 0.02f), new Vector3(0f, 0f, 12f), new Vector3(0.12f, 0.036f, 0.055f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Mirror_OuterShell", mirrorRoot.transform,
                new Vector3(0.0f, 0.0f, 0.025f), Vector3.zero, new Vector3(0.185f, 0.112f, 0.055f), bodyTrim);

            // UV-Mapped Mirror Glass Quad facing driver (-Z)
            Mesh mirrorGlassMesh = CockpitMeshPrimitives.CreateMirrorGlassQuadMesh(0.165f, 0.095f);
            GameObject mirrorGlass = CockpitMeshPrimitives.CreateCustomMeshPart(
                "Mirror_ReflectiveGlassSurface", mirrorRoot.transform, mirrorGlassMesh,
                new Vector3(0f, 0f, -0.005f), Vector3.zero, Vector3.one, mirrorSurfaceMat);

            // Dedicated Rear-Facing Mirror Camera (renders exterior highway & right guardrail into RenderTexture)
            var mirrorCamObj = CreateChild("Mirror_RealTimeCamera", mirrorRoot.transform);
            mirrorCamObj.transform.localPosition = new Vector3(0.02f, 0.0f, -0.04f);
            // Look rearward and slightly outward along right highway flank
            mirrorCamObj.transform.localEulerAngles = new Vector3(2.5f, 172f, 0f);

            var mirrorCamera = mirrorCamObj.AddComponent<Camera>();
            mirrorCamera.clearFlags = CameraClearFlags.Skybox;
            mirrorCamera.backgroundColor = new Color(0.55f, 0.68f, 0.82f, 1f);

            mirrorRenderer.Initialize(
                mirrorCamera,
                mirrorGlass.GetComponent<MeshRenderer>(),
                qualityConfig,
                externalRenderTexture,
                initialTier);

            return mirrorRenderer;
        }

        private static DriverCameraRig BuildDriverCameraRig(Transform parent)
        {
            var rigObj = CreateChild("07_DriverCameraRig_RHD", parent);
            var rig = rigObj.AddComponent<DriverCameraRig>();

            var camObj = CreateChild("MainDriverCamera", rigObj.transform);
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.58f, 0.72f, 0.86f, 1f);
            camObj.AddComponent<AudioListener>();

            rig.Initialize(cam, rigObj.transform);
            return rig;
        }

        private static Transform BuildCabinLighting(Transform parent)
        {
            var lightingRoot = CreateChild("08_CabinLightingRig", parent);

            // Soft indirect cabin dome fill (low range, zero harsh shadows — keeps leather readable without fake bloom)
            var domeLightObj = CreateChild("Light_CabinDomeFill", lightingRoot.transform);
            domeLightObj.transform.localPosition = new Vector3(0.05f, 1.31f, 0.10f);
            var domeLight = domeLightObj.AddComponent<Light>();
            domeLight.type = LightType.Point;
            domeLight.color = new Color(1.0f, 0.94f, 0.86f);
            domeLight.intensity = 0.45f;
            domeLight.range = 2.2f;
            domeLight.shadows = LightShadows.None;

            // Subtle dash bounce fill so brushed gunmetal & cognac stitch highlights read cleanly
            var dashFillObj = CreateChild("Light_DashIndirectBounce", lightingRoot.transform);
            dashFillObj.transform.localPosition = new Vector3(0.10f, 0.98f, 0.22f);
            var dashFill = dashFillObj.AddComponent<Light>();
            dashFill.type = LightType.Point;
            dashFill.color = new Color(0.86f, 0.92f, 1.0f);
            dashFill.intensity = 0.25f;
            dashFill.range = 1.6f;
            dashFill.shadows = LightShadows.None;

            return lightingRoot.transform;
        }

        private static Transform BuildPedal(
            string pedalName,
            Transform parent,
            Vector3 localPosition,
            Vector3 padScale,
            Material silver,
            Material obsidian)
        {
            var pedalPivot = CreateChild(pedalName, parent);
            pedalPivot.transform.localPosition = localPosition;

            CockpitMeshPrimitives.CreateBoxPart("Pedal_Arm", pedalPivot.transform,
                new Vector3(0f, 0.09f, 0.045f), new Vector3(-22f, 0f, 0f), new Vector3(0.016f, 0.18f, 0.016f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart("Pedal_MetallicPad", pedalPivot.transform,
                Vector3.zero, new Vector3(-24f, 0f, 0f), padScale, silver);

            return pedalPivot.transform;
        }

        private static Transform CreateGearSlotMarker(string slotName, Transform parent, Vector3 localPos, Material mat)
        {
            GameObject marker = CockpitMeshPrimitives.CreateCylinderPart(
                slotName, parent, localPos, Vector3.zero, new Vector3(0.010f, 0.002f, 0.010f), mat);
            return marker.transform;
        }

        private static GameObject CreateChild(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void RemoveColliderSafe(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(col);
            else UnityEngine.Object.DestroyImmediate(col);
        }
    }
}
