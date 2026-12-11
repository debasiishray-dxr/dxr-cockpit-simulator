// DXR Cockpit Simulator — Phase 1 Unity EditMode Automated Verification Suite
// Validates hierarchy, PBR materials, RHD driver camera, RenderTexture right mirror, H-pattern shifter geometry,
// mobile polygon budgets, scene generation, and Android ARM64 configuration.

using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using DXR.Core;
using DXR.Cockpit;

namespace DXR.Cockpit.Tests.EditMode
{
    public sealed class Phase1CockpitFoundationTests
    {
        private CockpitBuildResult _buildResult;

        [SetUp]
        public void SetUp()
        {
            _buildResult = CockpitHierarchyBuilder.BuildCompletePhase1Setup(
                initialTier: CockpitQualityTier.Medium);
        }

        [TearDown]
        public void TearDown()
        {
            if (_buildResult != null)
            {
                if (_buildResult.CockpitRoot != null)
                {
                    UnityEngine.Object.DestroyImmediate(_buildResult.CockpitRoot);
                }
                if (_buildResult.EnvironmentRoot != null)
                {
                    UnityEngine.Object.DestroyImmediate(_buildResult.EnvironmentRoot);
                }
            }
        }

        [Test]
        public void CockpitHierarchy_ContainsAllRequiredRhdAssembliesAndPassesValidation()
        {
            Assert.IsNotNull(_buildResult.CockpitRoot);
            Assert.IsNotNull(_buildResult.CockpitRig);
            Assert.IsNotNull(_buildResult.CockpitRig.Dashboard);
            Assert.IsNotNull(_buildResult.CockpitRig.SteeringWheel);
            Assert.IsNotNull(_buildResult.CockpitRig.ManualShifter);
            Assert.IsNotNull(_buildResult.CockpitRig.DriverCameraRig);
            Assert.IsNotNull(_buildResult.CockpitRig.RightSideMirror);
            Assert.IsNotNull(_buildResult.CockpitRig.InteriorSeatsAndDoors);
            Assert.IsNotNull(_buildResult.CockpitRig.WindshieldAndGlass);
            Assert.IsNotNull(_buildResult.CockpitRig.CabinLightingRoot);

            CockpitValidationReport report = _buildResult.CockpitRig.ValidateIntegrity();
            Assert.IsTrue(report.IsValid, report.Summary);
            Assert.AreEqual(0, report.MissingMaterialRenderers, "Every cockpit renderer must have an assigned PBR material.");
        }

        [Test]
        public void SteeringWheel_IsRightHandDriveWithUnbrandedHubAndValidRotationPivot()
        {
            SteeringWheelVisual steering = _buildResult.CockpitRig.SteeringWheel;
            Assert.IsNotNull(steering);
            Assert.Greater(steering.transform.localPosition.x, 0.25f, "Steering wheel must sit on the right-hand-drive side (+X).");
            Assert.IsNotNull(steering.SteeringPivot, "Steering wheel must have a dedicated rotation pivot.");
            Assert.IsNotNull(steering.CentralHub, "Central hub transform must exist.");

            steering.SetVisualAngleDegrees(180f);
            Assert.AreEqual(180f, steering.CurrentVisualAngleDegrees, 0.01f);

            // Clamp beyond 900 deg lock-to-lock (450 deg per side)
            steering.SetVisualAngleDegrees(900f);
            Assert.AreEqual(steering.MaxLockDegreesPerSide, steering.CurrentVisualAngleDegrees, 0.01f);
        }

        [Test]
        public void ManualShifter_RepresentsAllSevenHPatternPositionsAndThreePedals()
        {
            ManualShifterVisual shifter = _buildResult.CockpitRig.ManualShifter;
            Assert.IsNotNull(shifter);
            Assert.IsNotNull(shifter.LeverPivot);
            Assert.IsNotNull(shifter.HGatePlate);
            Assert.AreEqual(7, shifter.GearSlotMarkers.Count, "H-pattern gate must represent R, N, 1, 2, 3, 4, 5.");

            // Verify 3-pedal RHD footwell order left-to-right: Clutch < Brake < Accelerator
            Assert.IsNotNull(shifter.ClutchPedal);
            Assert.IsNotNull(shifter.BrakePedal);
            Assert.IsNotNull(shifter.AcceleratorPedal);
            Assert.Less(shifter.ClutchPedal.position.x, shifter.BrakePedal.position.x);
            Assert.Less(shifter.BrakePedal.position.x, shifter.AcceleratorPedal.position.x);

            foreach (ManualGearPosition gear in Enum.GetValues(typeof(ManualGearPosition)))
            {
                shifter.SetDisplayedGearSlot(gear);
                Assert.AreEqual(gear, shifter.DisplayedGearSlot);
            }
        }

        [Test]
        public void PbrMaterials_HavePhysicallySensibleMetallicSmoothnessAndLowEmission()
        {
            CockpitMaterialCatalog catalog = _buildResult.CockpitRig.MaterialCatalog;
            Assert.IsNotNull(catalog);

            CockpitMaterialSpec obsidian = catalog.GetSpec(CockpitMaterialKind.MatteObsidianLeather);
            CockpitMaterialSpec cognac = catalog.GetSpec(CockpitMaterialKind.PerforatedCognacLeather);
            CockpitMaterialSpec gunmetal = catalog.GetSpec(CockpitMaterialKind.BrushedDarkGunmetal);
            CockpitMaterialSpec silver = catalog.GetSpec(CockpitMaterialKind.SatinMachinedSilver);
            CockpitMaterialSpec piano = catalog.GetSpec(CockpitMaterialKind.GlossyPianoBlack);
            CockpitMaterialSpec oled = catalog.GetSpec(CockpitMaterialKind.AntiGlareOledGlass);

            // Non-metallic leathers
            Assert.AreEqual(0f, obsidian.Metallic, 0.001f);
            Assert.Less(obsidian.Smoothness, 0.45f);
            Assert.AreEqual(0f, cognac.Metallic, 0.001f);
            Assert.Less(cognac.Smoothness, 0.50f);

            // Metallic trim
            Assert.Greater(gunmetal.Metallic, 0.75f);
            Assert.Greater(silver.Metallic, 0.85f);

            // Glossy acrylic piano black
            Assert.Greater(piano.Smoothness, 0.85f);

            // Restrained OLED display emission (no unrealistic glow)
            Assert.IsTrue(oled.EnableEmission);
            Assert.LessOrEqual(oled.EmissionColor.maxColorComponent, 0.15f);
        }

        [Test]
        public void DriverCameraRig_EnforcesRhdPositionFovClampAndSafeSeatBounds()
        {
            DriverCameraRig rig = _buildResult.CockpitRig.DriverCameraRig;
            Assert.IsNotNull(rig);
            Assert.IsNotNull(rig.DriverCamera);
            Assert.Greater(rig.BaseLocalPosition.x, 0.25f, "Driver eye-point must be positioned on the RHD right side.");
            Assert.IsTrue(rig.ValidateNoClipping(), "Driver camera must pass anti-clipping and near-plane checks.");

            rig.SetFieldOfView(120f);
            Assert.AreEqual(75f, rig.FieldOfView, 0.01f, "FOV must clamp to max 75 degrees.");

            rig.SetFieldOfView(20f);
            Assert.AreEqual(45f, rig.FieldOfView, 0.01f, "FOV must clamp to min 45 degrees.");

            // Extreme seat offset must clamp within safe anti-clipping box
            rig.SetSeatAdjustment(new Vector3(5f, 5f, 5f), new Vector3(90f, 180f, 45f));
            Vector3 expectedMaxPos = rig.BaseLocalPosition + rig.SeatOffsetMax;
            Assert.AreEqual(expectedMaxPos.x, rig.CurrentPose.LocalPosition.x, 0.001f);
            Assert.AreEqual(expectedMaxPos.y, rig.CurrentPose.LocalPosition.y, 0.001f);
            Assert.AreEqual(expectedMaxPos.z, rig.CurrentPose.LocalPosition.z, 0.001f);
        }

        [Test]
        public void RightSideMirror_UsesGenuineCameraRenderTextureAndQualityScaling()
        {
            RightSideMirrorRenderer mirror = _buildResult.CockpitRig.RightSideMirror;
            Assert.IsNotNull(mirror);
            Assert.IsTrue(mirror.ValidateMirrorSetup(), "Mirror must have live Camera + RenderTexture assigned.");
            Assert.IsTrue(mirror.IsHorizontalFlipEnabled, "Right mirror must apply horizontal reflection orientation.");
            Assert.AreSame(mirror.TargetRenderTexture, mirror.MirrorCamera.targetTexture);

            mirror.ApplyQualityTier(CockpitQualityTier.Low);
            Assert.AreEqual(256, mirror.ResolutionWidth);
            Assert.AreEqual(128, mirror.ResolutionHeight);
            Assert.AreEqual(15, mirror.TargetRefreshRateHz);

            mirror.ApplyQualityTier(CockpitQualityTier.High);
            Assert.AreEqual(512, mirror.ResolutionWidth);
            Assert.AreEqual(256, mirror.ResolutionHeight);
            Assert.AreEqual(60, mirror.TargetRefreshRateHz);
        }

        [Test]
        public void CockpitPolygonBudget_StaysWellWithinAndroidMobileEnvelope()
        {
            int triangleCount = _buildResult.CockpitRig.CalculateTriangleCount();
            Assert.Greater(triangleCount, 500, "Cockpit must contain real 3D geometry.");
            Assert.Less(triangleCount, 35000, "Phase 1 cockpit blockout should stay comfortably inside Low-tier ARM64 triangle budget.");
        }

        [Test]
        public void HighwayVerificationEnvironment_ExistsAheadAndBehindForWindshieldAndMirror()
        {
            Assert.IsNotNull(_buildResult.EnvironmentRoot);
            Assert.IsNotNull(_buildResult.PrimarySunLight);
            Assert.AreEqual(LightType.Directional, _buildResult.PrimarySunLight.type);

            Transform road = _buildResult.EnvironmentRoot.transform.Find("Highway_AsphaltDeck");
            Transform rightGuardrail = _buildResult.EnvironmentRoot.transform.Find("Highway_Guardrail_Right");
            Assert.IsNotNull(road, "Highway asphalt road deck must exist.");
            Assert.IsNotNull(rightGuardrail, "Right highway guardrail must exist for mirror verification.");
        }

        [Test]
        public void AndroidConfigurationBlueprint_SpecifiesArm64Il2CppAndVulkan()
        {
            string profilePath = Path.Combine(Application.dataPath, "DXR/Settings/DXR_Android_URP_Profile.json");
            Assert.IsTrue(File.Exists(profilePath), $"Expected Android URP profile at {profilePath}");

            string json = File.ReadAllText(profilePath);
            Assert.IsTrue(json.Contains("\"IL2CPP\""), "Android profile must specify IL2CPP.");
            Assert.IsTrue(json.Contains("\"ARM64\""), "Android profile must target ARM64.");
            Assert.IsTrue(json.Contains("\"Vulkan\""), "Android profile must prioritize Vulkan.");
            Assert.IsTrue(json.Contains("\"URP_Mobile_Low\""), "Low quality tier missing.");
            Assert.IsTrue(json.Contains("\"URP_Mobile_Medium\""), "Medium quality tier missing.");
            Assert.IsTrue(json.Contains("\"URP_Mobile_High\""), "High quality tier missing.");
        }
    }
}
