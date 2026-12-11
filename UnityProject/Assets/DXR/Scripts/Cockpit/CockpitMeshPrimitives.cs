// DXR Cockpit Simulator — Phase 1 Original Procedural 3D Mesh Primitives
// Watertight, UV-mapped, mobile-budgeted original 3D automotive meshes (steering rim torus, dial rings, beveled panels).

using UnityEngine;

namespace DXR.Cockpit
{
    /// <summary>
    /// Generates clean, original, mobile-optimized 3D Mesh geometry for DXR cockpit components.
    /// Zero third-party or ripped automotive assets.
    /// </summary>
    public static class CockpitMeshPrimitives
    {
        /// <summary>
        /// Generates a 3D steering wheel torus rim in the XY plane (rotates cleanly around local Z axis),
        /// with a subtle sport flat-bottom contour inspired by modern GT steering ergonomics.
        /// </summary>
        public static Mesh CreateSteeringRimMesh(
            float majorRadius = 0.175f,
            float minorRadius = 0.0175f,
            int majorSegments = 40,
            int minorSegments = 14,
            float flatBottomFactor = 0.08f)
        {
            var mesh = new Mesh { name = "SM_DXR_SteeringWheelRim" };

            int ringCount = majorSegments + 1;
            int tubeCount = minorSegments + 1;
            int vertCount = ringCount * tubeCount;

            var vertices = new Vector3[vertCount];
            var normals = new Vector3[vertCount];
            var uvs = new Vector2[vertCount];
            var triangles = new int[majorSegments * minorSegments * 6];

            int vIndex = 0;
            for (int i = 0; i <= majorSegments; i++)
            {
                float u = (float)i / majorSegments;
                float theta = u * Mathf.PI * 2f;
                float cosT = Mathf.Cos(theta);
                float sinT = Mathf.Sin(theta);

                // Subtle sport flat-bottom profile near the bottom arc (sinT < -0.65).
                float localMajor = majorRadius;
                if (sinT < -0.65f)
                {
                    float bottomWeight = (-sinT - 0.65f) / 0.35f;
                    localMajor *= 1f - (flatBottomFactor * bottomWeight * bottomWeight);
                }

                Vector3 center = new Vector3(cosT * localMajor, sinT * localMajor, 0f);
                Vector3 radial = new Vector3(cosT, sinT, 0f);

                for (int j = 0; j <= minorSegments; j++)
                {
                    float v = (float)j / minorSegments;
                    float phi = v * Mathf.PI * 2f;
                    float cosP = Mathf.Cos(phi);
                    float sinP = Mathf.Sin(phi);

                    Vector3 normal = (radial * cosP) + (Vector3.forward * sinP);
                    vertices[vIndex] = center + (normal * minorRadius);
                    normals[vIndex] = normal.normalized;
                    uvs[vIndex] = new Vector2(u * 4f, v);
                    vIndex++;
                }
            }

            int tIndex = 0;
            for (int i = 0; i < majorSegments; i++)
            {
                for (int j = 0; j < minorSegments; j++)
                {
                    int a = i * tubeCount + j;
                    int b = (i + 1) * tubeCount + j;
                    int c = (i + 1) * tubeCount + (j + 1);
                    int d = i * tubeCount + (j + 1);

                    triangles[tIndex++] = a;
                    triangles[tIndex++] = b;
                    triangles[tIndex++] = c;

                    triangles[tIndex++] = a;
                    triangles[tIndex++] = c;
                    triangles[tIndex++] = d;
                }
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Generates a machined metallic circular bezel ring for dual instrument cluster dials.
        /// </summary>
        public static Mesh CreateDialBezelRingMesh(
            float outerRadius = 0.062f,
            float tubeRadius = 0.0045f,
            int majorSegments = 32,
            int minorSegments = 10)
        {
            Mesh ring = CreateSteeringRimMesh(outerRadius, tubeRadius, majorSegments, minorSegments, 0f);
            ring.name = "SM_DXR_ClusterDialBezel";
            return ring;
        }

        /// <summary>
        /// Generates a single-sided UV-mapped mirror glass quad facing -Z (toward the driver inside the cabin).
        /// </summary>
        public static Mesh CreateMirrorGlassQuadMesh(float width = 0.165f, float height = 0.095f)
        {
            var mesh = new Mesh { name = "SM_DXR_RightMirrorGlass" };
            float hw = width * 0.5f;
            float hh = height * 0.5f;

            // Slightly tapered outer edge for realistic automotive wing mirror silhouette.
            mesh.vertices = new[]
            {
                new Vector3(-hw, -hh, 0f),
                new Vector3(hw, -hh * 0.86f, 0f),
                new Vector3(hw * 0.94f, hh * 0.92f, 0f),
                new Vector3(-hw, hh, 0f)
            };

            mesh.normals = new[]
            {
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back
            };

            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, 1f)
            };

            mesh.triangles = new[] { 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Creates a primitive GameObject with mesh, material, local transform, and optional collider removal.
        /// </summary>
        public static GameObject CreateBoxPart(
            string partName,
            Transform parent,
            Vector3 localPosition,
            Vector3 localEulerAngles,
            Vector3 localScale,
            Material material,
            bool removeCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = partName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localEulerAngles = localEulerAngles;
            go.transform.localScale = localScale;

            ApplyRendererAndCollider(go, material, removeCollider);
            return go;
        }

        /// <summary>
        /// Creates a cylindrical part (shift stalk, rotary knob, column shaft, hub core).
        /// </summary>
        public static GameObject CreateCylinderPart(
            string partName,
            Transform parent,
            Vector3 localPosition,
            Vector3 localEulerAngles,
            Vector3 localScale,
            Material material,
            bool removeCollider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = partName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localEulerAngles = localEulerAngles;
            go.transform.localScale = localScale;

            ApplyRendererAndCollider(go, material, removeCollider);
            return go;
        }

        /// <summary>
        /// Creates a custom MeshFilter + MeshRenderer GameObject for procedural automotive meshes.
        /// </summary>
        public static GameObject CreateCustomMeshPart(
            string partName,
            Transform parent,
            Mesh mesh,
            Vector3 localPosition,
            Vector3 localEulerAngles,
            Vector3 localScale,
            Material material)
        {
            var go = new GameObject(partName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localEulerAngles = localEulerAngles;
            go.transform.localScale = localScale;

            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return go;
        }

        private static void ApplyRendererAndCollider(GameObject go, Material material, bool removeCollider)
        {
            var renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }

            if (removeCollider)
            {
                var collider = go.GetComponent<Collider>();
                if (collider != null)
                {
                    if (Application.isPlaying)
                    {
                        Object.Destroy(collider);
                    }
                    else
                    {
                        Object.DestroyImmediate(collider);
                    }
                }
            }
        }
    }
}
