using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
public class DenseSnowPlane : MonoBehaviour
{
    [Tooltip("Edge length in world units. Keep equal to SnowPainter 'size' (and centred on the world origin).")]
    [SerializeField] private float size = 80f;

    [Tooltip("Quads per side. 256 on 20 units is about 8 cm per quad.")]
    [Range(16, 512)]
    [SerializeField] private int resolution = 256;

    private void Awake() => Build();

    [ContextMenu("Rebuild")]
    private void Build()
    {
        int verts = resolution + 1;
        var positions = new Vector3[verts * verts];
        var normals = new Vector3[verts * verts];
        var uvs = new Vector2[verts * verts];
        var indices = new int[resolution * resolution * 6];

        for (int z = 0; z < verts; z++)
        {
            for (int x = 0; x < verts; x++)
            {
                int i = z * verts + x;
                float u = (float)x / resolution;
                float v = (float)z / resolution;
                positions[i] = new Vector3((u - 0.5f) * size, 0f, (v - 0.5f) * size);
                normals[i] = Vector3.up;
                uvs[i] = new Vector2(u, v);
            }
        }

        int t = 0;
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int i = z * verts + x;
                indices[t++] = i;
                indices[t++] = i + verts;
                indices[t++] = i + 1;
                indices[t++] = i + 1;
                indices[t++] = i + verts;
                indices[t++] = i + verts + 1;
            }
        }

        var mesh = new Mesh { name = "DenseSnowPlane", indexFormat = IndexFormat.UInt32 };
        mesh.vertices = positions;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = indices;

        mesh.bounds = new Bounds(Vector3.zero, new Vector3(size, 4f, size));

        GetComponent<MeshFilter>().sharedMesh = mesh;

        if (TryGetComponent(out MeshCollider col))
            col.sharedMesh = mesh;
    }
}
