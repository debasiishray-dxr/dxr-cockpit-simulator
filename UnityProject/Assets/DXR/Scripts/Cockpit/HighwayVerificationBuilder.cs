// DXR Cockpit Simulator — Phase 1 Basic Highway Verification Track Builder
// Provides visible exterior highway lanes, guardrails, coastal shoulder, horizon ridges, and golden-hour sun
// strictly for Phase 1 camera framing and right-side mirror RenderTexture verification (no traffic AI or streaming).

using System;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Generates a lightweight static multi-lane highway environment visible through both the windshield and right mirror.
    /// </summary>
    public static class HighwayVerificationBuilder
    {
        public static GameObject BuildBasicHighwayTrack(
            Func<CockpitMaterialKind, Material> mat,
            out Light sunLight)
        {
            var envRoot = new GameObject("DXR_HighwayVerificationTrack");

            Material asphalt = mat(CockpitMaterialKind.RoadAsphalt);
            Material marking = mat(CockpitMaterialKind.RoadMarking);
            Material guardrail = mat(CockpitMaterialKind.HighwayGuardrail);
            Material terrain = mat(CockpitMaterialKind.ExteriorTerrain);
            Material waterMat = mat(CockpitMaterialKind.AntiGlareOledGlass);

            // Multi-lane straight verification highway extending behind (-140m) and ahead (+420m)
            CockpitMeshPrimitives.CreateBoxPart(
                "Highway_AsphaltDeck", envRoot.transform,
                new Vector3(-1.2f, -0.05f, 140f), Vector3.zero, new Vector3(14.5f, 0.10f, 560f), asphalt);

            // Continuous shoulder lines & dashed lane lines
            CockpitMeshPrimitives.CreateBoxPart(
                "Highway_ShoulderLineRight", envRoot.transform,
                new Vector3(5.6f, 0.008f, 140f), Vector3.zero, new Vector3(0.16f, 0.01f, 560f), marking);
            CockpitMeshPrimitives.CreateBoxPart(
                "Highway_ShoulderLineLeft", envRoot.transform,
                new Vector3(-8.0f, 0.008f, 140f), Vector3.zero, new Vector3(0.16f, 0.01f, 560f), marking);

            var dashesRoot = new GameObject("Highway_LaneDashes");
            dashesRoot.transform.SetParent(envRoot.transform, false);
            for (int z = -120; z <= 380; z += 14)
            {
                CockpitMeshPrimitives.CreateBoxPart(
                    $"Dash_Center_{z}", dashesRoot.transform,
                    new Vector3(-1.2f, 0.008f, z), Vector3.zero, new Vector3(0.14f, 0.01f, 5.5f), marking);
                CockpitMeshPrimitives.CreateBoxPart(
                    $"Dash_RightLane_{z}", dashesRoot.transform,
                    new Vector3(2.2f, 0.008f, z), Vector3.zero, new Vector3(0.14f, 0.01f, 5.5f), marking);
            }

            // Left & right metallic guardrails (key visual alignment cues in the right wing mirror)
            CockpitMeshPrimitives.CreateBoxPart(
                "Highway_Guardrail_Right", envRoot.transform,
                new Vector3(6.6f, 0.72f, 140f), Vector3.zero, new Vector3(0.12f, 0.32f, 560f), guardrail);
            CockpitMeshPrimitives.CreateBoxPart(
                "Highway_Guardrail_Left", envRoot.transform,
                new Vector3(-9.0f, 0.72f, 140f), Vector3.zero, new Vector3(0.12f, 0.32f, 560f), guardrail);

            // Coastal shoulder terrain & right-side lake plane for horizon depth
            CockpitMeshPrimitives.CreateBoxPart(
                "Exterior_ShoulderTerrainLeft", envRoot.transform,
                new Vector3(-48f, -0.35f, 140f), Vector3.zero, new Vector3(76f, 0.5f, 620f), terrain);
            CockpitMeshPrimitives.CreateBoxPart(
                "Exterior_CoastalWaterRight", envRoot.transform,
                new Vector3(62f, -0.45f, 140f), Vector3.zero, new Vector3(105f, 0.2f, 620f), waterMat);

            // Distant Mountain Horizon Ridges (forward windshield & rearward mirror silhouette)
            CockpitMeshPrimitives.CreateBoxPart(
                "Exterior_HorizonRidgeForward", envRoot.transform,
                new Vector3(15f, 14f, 410f), new Vector3(0f, -8f, 0f), new Vector3(260f, 34f, 24f), terrain);
            CockpitMeshPrimitives.CreateBoxPart(
                "Exterior_HorizonRidgeRear", envRoot.transform,
                new Vector3(10f, 12f, -155f), new Vector3(0f, 6f, 0f), new Vector3(220f, 28f, 24f), terrain);

            // Physically grounded golden-hour directional sunlight
            var sunObj = new GameObject("Light_DirectionalSun_GoldenHour");
            sunObj.transform.SetParent(envRoot.transform, false);
            sunObj.transform.localEulerAngles = new Vector3(22f, -28f, 0f);
            sunLight = sunObj.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = new Color(1.0f, 0.91f, 0.78f);
            sunLight.intensity = 1.85f;
            sunLight.shadows = LightShadows.Soft;
            sunLight.shadowStrength = 0.72f;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.66f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.39f, 0.35f);
            RenderSettings.ambientGroundColor = new Color(0.14f, 0.13f, 0.12f);

            return envRoot;
        }
    }
}
