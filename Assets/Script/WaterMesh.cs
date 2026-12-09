using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WaterMesh : MonoBehaviour
{
    public int xVertices = 100;
    public int zVertices = 100;
    public float width = 50f;
    public float length = 50f;

    void OnEnable()
    {
        GenerateMesh();
    }

    void OnValidate()
    {
        GenerateMesh();
    }

    public void GenerateMesh()
    {
        if (xVertices < 2) xVertices = 2;
        if (zVertices < 2) zVertices = 2;

        Mesh mesh = new Mesh();
        mesh.name = "HighResWaterMesh";

        // Allow more than 65,535 vertices if high resolution is chosen
        if (xVertices * zVertices > 65000)
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        Vector3[] vertices = new Vector3[xVertices * zVertices];
        Vector2[] uvs = new Vector2[xVertices * zVertices];
        int[] triangles = new int[(xVertices - 1) * (zVertices - 1) * 6];

        float stepX = width / (xVertices - 1);
        float stepZ = length / (zVertices - 1);

        // Center the plane around (0, 0, 0)
        float startX = -width * 0.5f;
        float startZ = -length * 0.5f;

        int vertIndex = 0;
        for (int z = 0; z < zVertices; z++)
        {
            for (int x = 0; x < xVertices; x++)
            {
                float posX = startX + x * stepX;
                float posZ = startZ + z * stepZ;

                vertices[vertIndex] = new Vector3(posX, 0f, posZ);
                uvs[vertIndex] = new Vector2((float)x / (xVertices - 1), (float)z / (zVertices - 1));
                vertIndex++;
            }
        }

        int triIndex = 0;
        for (int z = 0; z < zVertices - 1; z++)
        {
            for (int x = 0; x < xVertices - 1; x++)
            {
                int v = z * xVertices + x;

                // First triangle
                triangles[triIndex + 0] = v;
                triangles[triIndex + 1] = v + xVertices;
                triangles[triIndex + 2] = v + 1;

                // Second triangle
                triangles[triIndex + 3] = v + 1;
                triangles[triIndex + 4] = v + xVertices;
                triangles[triIndex + 5] = v + xVertices + 1;

                triIndex += 6;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        MeshFilter mf = GetComponent<MeshFilter>();
        if (Application.isPlaying)
        {
            mf.mesh = mesh;
        }
        else
        {
            mf.sharedMesh = mesh;
        }
    }
}
