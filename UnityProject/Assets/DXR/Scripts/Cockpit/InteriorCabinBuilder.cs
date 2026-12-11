// DXR Cockpit Simulator — Phase 1 Seats, Doors, Cabin Shell & Windshield Builder
// Builds perforated cognac leather front seats, RHD door panels/armrests, A-pillars, and windshield glass.

using System;
using UnityEngine;
using DXR.Core;

namespace DXR.Cockpit
{
    /// <summary>
    /// Modular builder for the interior cognac seats, door panels, cabin structure, and windshield glazing.
    /// </summary>
    public static class InteriorCabinBuilder
    {
        public static Transform BuildSeatsDoorsAndCabinShell(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat)
        {
            var root = CreateChild("04_SeatsDoorsAndInterior", parent);

            Material obsidian = mat(CockpitMaterialKind.MatteObsidianLeather);
            Material cognac = mat(CockpitMaterialKind.PerforatedCognacLeather);
            Material gunmetal = mat(CockpitMaterialKind.BrushedDarkGunmetal);
            Material piano = mat(CockpitMaterialKind.GlossyPianoBlack);
            Material silver = mat(CockpitMaterialKind.SatinMachinedSilver);

            // Front Driver Seat (Right Side, X = +0.36m) & Front Passenger Seat (Left Side, X = -0.36m)
            BuildCognacSeat("Seat_Driver_RHD", root.transform, new Vector3(0.36f, 0.28f, -0.22f), cognac, obsidian);
            BuildCognacSeat("Seat_Passenger_LHD", root.transform, new Vector3(-0.36f, 0.28f, -0.22f), cognac, obsidian);

            // Right Driver Door Panel (X = +0.76m) & Left Passenger Door Panel (X = -0.76m)
            BuildDoorPanel("DoorPanel_RightDriver", root.transform, 0.76f, true, obsidian, cognac, gunmetal, piano, silver);
            BuildDoorPanel("DoorPanel_LeftPassenger", root.transform, -0.76f, false, obsidian, cognac, gunmetal, piano, silver);

            // Cabin Floor, A-Pillars, Roof Header & Rear Bulkhead
            CockpitMeshPrimitives.CreateBoxPart(
                "Cabin_FloorPan", root.transform,
                new Vector3(0f, 0.08f, 0.06f), Vector3.zero, new Vector3(1.56f, 0.05f, 1.56f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cabin_RoofHeader", root.transform,
                new Vector3(0f, 1.38f, 0.28f), new Vector3(-6f, 0f, 0f), new Vector3(1.48f, 0.06f, 0.84f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cabin_APillar_Right", root.transform,
                new Vector3(0.73f, 1.15f, 0.68f), new Vector3(-34f, 0f, 5f), new Vector3(0.075f, 0.62f, 0.085f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cabin_APillar_Left", root.transform,
                new Vector3(-0.73f, 1.15f, 0.68f), new Vector3(-34f, 0f, -5f), new Vector3(0.075f, 0.62f, 0.085f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart(
                "Cabin_RearBulkhead", root.transform,
                new Vector3(0f, 0.72f, -0.72f), Vector3.zero, new Vector3(1.56f, 1.28f, 0.06f), obsidian);

            return root.transform;
        }

        public static Transform BuildWindshieldAndWindows(
            Transform parent,
            Func<CockpitMaterialKind, Material> mat)
        {
            var root = CreateChild("05_WindshieldAndGlass", parent);
            Material glass = mat(CockpitMaterialKind.WindshieldGlass);

            CockpitMeshPrimitives.CreateBoxPart(
                "Windshield_FrontGlass", root.transform,
                new Vector3(0f, 1.15f, 0.78f), new Vector3(-34f, 0f, 0f), new Vector3(1.44f, 0.62f, 0.008f), glass);
            CockpitMeshPrimitives.CreateBoxPart(
                "Window_RightSideGlass", root.transform,
                new Vector3(0.76f, 1.12f, 0.16f), new Vector3(0f, 0f, 7f), new Vector3(0.006f, 0.44f, 0.88f), glass);
            CockpitMeshPrimitives.CreateBoxPart(
                "Window_LeftSideGlass", root.transform,
                new Vector3(-0.76f, 1.12f, 0.16f), new Vector3(0f, 0f, -7f), new Vector3(0.006f, 0.44f, 0.88f), glass);

            return root.transform;
        }

        private static void BuildCognacSeat(
            string seatName,
            Transform parent,
            Vector3 localPosition,
            Material cognac,
            Material obsidian)
        {
            var seat = CreateChild(seatName, parent);
            seat.transform.localPosition = localPosition;

            CockpitMeshPrimitives.CreateBoxPart("Seat_CushionBase", seat.transform,
                new Vector3(0f, 0.14f, 0.08f), new Vector3(-4f, 0f, 0f), new Vector3(0.46f, 0.11f, 0.48f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Seat_BolsterLeft", seat.transform,
                new Vector3(-0.23f, 0.19f, 0.08f), new Vector3(-4f, 0f, -16f), new Vector3(0.08f, 0.12f, 0.46f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Seat_BolsterRight", seat.transform,
                new Vector3(0.23f, 0.19f, 0.08f), new Vector3(-4f, 0f, 16f), new Vector3(0.08f, 0.12f, 0.46f), cognac);

            CockpitMeshPrimitives.CreateBoxPart("Seat_Backrest", seat.transform,
                new Vector3(0f, 0.48f, -0.18f), new Vector3(-13f, 0f, 0f), new Vector3(0.48f, 0.60f, 0.11f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Seat_Headrest", seat.transform,
                new Vector3(0f, 0.86f, -0.25f), new Vector3(-6f, 0f, 0f), new Vector3(0.24f, 0.19f, 0.09f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Seat_RearShell", seat.transform,
                new Vector3(0f, 0.48f, -0.24f), new Vector3(-13f, 0f, 0f), new Vector3(0.46f, 0.56f, 0.03f), obsidian);
        }

        private static void BuildDoorPanel(
            string panelName,
            Transform parent,
            float xPos,
            bool isDriverDoor,
            Material obsidian,
            Material cognac,
            Material gunmetal,
            Material piano,
            Material silver)
        {
            var door = CreateChild(panelName, parent);
            door.transform.localPosition = new Vector3(xPos, 0.56f, 0.16f);
            float inwardSign = xPos > 0f ? -1f : 1f;

            CockpitMeshPrimitives.CreateBoxPart("Door_UpperObsidianTrim", door.transform,
                new Vector3(0f, 0.25f, 0f), Vector3.zero, new Vector3(0.06f, 0.16f, 0.96f), obsidian);
            CockpitMeshPrimitives.CreateBoxPart("Door_BrushedGunmetalStrip", door.transform,
                new Vector3(inwardSign * 0.032f, 0.20f, 0.04f), Vector3.zero, new Vector3(0.018f, 0.045f, 0.82f), gunmetal);
            CockpitMeshPrimitives.CreateBoxPart("Door_LowerCognacPanel", door.transform,
                new Vector3(0f, -0.05f, 0f), Vector3.zero, new Vector3(0.06f, 0.44f, 0.96f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Door_CognacArmrest", door.transform,
                new Vector3(inwardSign * 0.065f, 0.02f, -0.04f), Vector3.zero, new Vector3(0.11f, 0.065f, 0.62f), cognac);
            CockpitMeshPrimitives.CreateBoxPart("Door_SpeakerGrille", door.transform,
                new Vector3(inwardSign * 0.034f, 0.24f, 0.28f), Vector3.zero, new Vector3(0.014f, 0.075f, 0.16f), silver);

            if (isDriverDoor)
            {
                CockpitMeshPrimitives.CreateBoxPart("Door_WindowMirrorSwitchCluster", door.transform,
                    new Vector3(inwardSign * 0.068f, 0.058f, 0.12f), new Vector3(10f, 0f, 0f), new Vector3(0.058f, 0.016f, 0.19f), piano);
            }
        }

        private static GameObject CreateChild(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }
    }
}
