using Unity.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace RocketBoost.Editor
{
    internal static class PaletteSurface
    {
        public static bool TryPick(MeshRenderer renderer, Ray worldRay, out int slot, out Vector2 uv)
        {
            slot = -1;
            uv = default;
            if (!renderer.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null ||
                !renderer.bounds.IntersectRay(worldRay))
                return false;

            using var snapshot = MeshUtility.AcquireReadOnlyMeshData(filter.sharedMesh);
            Mesh.MeshData mesh = snapshot[0];
            if (!mesh.HasVertexAttribute(VertexAttribute.TexCoord0))
                return false;

            using var vertices = new NativeArray<Vector3>(mesh.vertexCount, Allocator.Temp);
            using var uvs = new NativeArray<Vector2>(mesh.vertexCount, Allocator.Temp);
            mesh.GetVertices(vertices);
            mesh.GetUVs(0, uvs);

            Matrix4x4 toLocal = renderer.worldToLocalMatrix;
            Vector3 origin = toLocal.MultiplyPoint3x4(worldRay.origin);
            Vector3 direction = toLocal.MultiplyVector(worldRay.direction);
            Material[] materials = renderer.sharedMaterials;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < Mathf.Min(materials.Length, mesh.subMeshCount); i++)
            {
                SubMeshDescriptor subMesh = mesh.GetSubMesh(i);
                if (subMesh.topology != MeshTopology.Triangles)
                    continue;

                using var indices = new NativeArray<int>(subMesh.indexCount, Allocator.Temp);
                mesh.GetIndices(indices, i);
                int cull = materials[i] != null && materials[i].HasProperty("_Cull")
                    ? (int)materials[i].GetFloat("_Cull")
                    : (int)CullMode.Back;

                for (int j = 0; j < indices.Length; j += 3)
                {
                    int a = indices[j], b = indices[j + 1], c = indices[j + 2];
                    if (!Intersect(origin, direction, vertices[a], vertices[b], vertices[c], cull,
                        out float distance, out float u, out float v) || distance >= nearest)
                        continue;

                    nearest = distance;
                    slot = i;
                    uv = uvs[a] * (1f - u - v) + uvs[b] * u + uvs[c] * v;
                }
            }

            return slot >= 0;
        }

        private static bool Intersect(Vector3 origin, Vector3 direction, Vector3 a, Vector3 b, Vector3 c,
            int cull, out float distance, out float u, out float v)
        {
            distance = u = v = 0f;
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            Vector3 perpendicular = Vector3.Cross(direction, ac);
            float determinant = Vector3.Dot(ab, perpendicular);
            if (Mathf.Abs(determinant) < 1e-10f ||
                (cull == (int)CullMode.Back && determinant < 0f) ||
                (cull == (int)CullMode.Front && determinant > 0f))
                return false;

            float inverse = 1f / determinant;
            Vector3 offset = origin - a;
            u = Vector3.Dot(offset, perpendicular) * inverse;
            if (u < 0f || u > 1f)
                return false;

            Vector3 cross = Vector3.Cross(offset, ab);
            v = Vector3.Dot(direction, cross) * inverse;
            distance = Vector3.Dot(ac, cross) * inverse;
            return v >= 0f && u + v <= 1f && distance >= 0f;
        }
    }
}
