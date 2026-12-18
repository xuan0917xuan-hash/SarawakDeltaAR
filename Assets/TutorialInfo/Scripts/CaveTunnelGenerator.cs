
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CaveTunnelGenerator : MonoBehaviour
{
    [Header("Tunnel Size")]
    public float width = 3.2f;
    public float height = 2.8f;
    public float depth = 5f;

    [Header("Rock Surface")]
    [Range(4, 30)] public int archSegments = 18;
    [Range(2, 20)] public int depthSegments = 8;
    public float roughness = 0.12f;

    [Header("Appearance")]
    public Color rockColor = new Color(0.16f, 0.15f, 0.14f);

    [ContextMenu("Generate 3D Cave Tunnel")]
    public void GenerateTunnel()
    {
        Mesh mesh = new Mesh();
        mesh.name = "3D Cave Tunnel";

        int columns = archSegments + 1;
        int rows = depthSegments + 1;

        Vector3[] vertices = new Vector3[columns * rows];
        int[] triangles = new int[archSegments * depthSegments * 6];

        for (int z = 0; z < rows; z++)
        {
            float v = (float)z / depthSegments;

            for (int x = 0; x < columns; x++)
            {
                float u = (float)x / archSegments;
                float angle = u * Mathf.PI;

                float px = (width * 0.5f) * Mathf.Cos(angle);
                float py = height * Mathf.Sin(angle);

                float noise =
                    Mathf.Sin(x * 1.7f + z * 1.2f) *
                    Mathf.Cos(x * 0.8f - z * 1.5f);

                px += noise * roughness;
                py += noise * roughness;

                float pz = v * depth;

                vertices[z * columns + x] =
                    new Vector3(px, py, pz);
            }
        }

        int t = 0;

        for (int z = 0; z < depthSegments; z++)
        {
            for (int x = 0; x < archSegments; x++)
            {
                int a = z * columns + x;
                int b = a + 1;
                int c = a + columns;
                int d = c + 1;

                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = b;

                triangles[t++] = b;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;

        Material mat = new Material(
            Shader.Find("Universal Render Pipeline/Lit") ??
            Shader.Find("Standard")
        );

        mat.color = rockColor;
        GetComponent<MeshRenderer>().sharedMaterial = mat;

        GenerateBackWall();
    }

    void GenerateBackWall()
    {
        Transform oldWall = transform.Find("Tunnel_Back_Wall");

        if (oldWall != null)
            DestroyImmediate(oldWall.gameObject);

        GameObject wall = new GameObject("Tunnel_Back_Wall");
        wall.transform.SetParent(transform, false);
        wall.transform.localPosition = Vector3.zero;

        MeshFilter filter = wall.AddComponent<MeshFilter>();
        MeshRenderer renderer = wall.AddComponent<MeshRenderer>();

        Vector3[] vertices = new Vector3[archSegments + 2];

        vertices[0] = new Vector3(0, height * 0.45f, depth);

        for (int i = 0; i <= archSegments; i++)
        {
            float angle = (float)i / archSegments * Mathf.PI;

            vertices[i + 1] = new Vector3(
                width * 0.5f * Mathf.Cos(angle),
                height * Mathf.Sin(angle),
                depth
            );
        }

        int[] triangles = new int[archSegments * 3];

        for (int i = 0; i < archSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        Mesh backMesh = new Mesh();
        backMesh.name = "Tunnel Back Wall";
        backMesh.vertices = vertices;
        backMesh.triangles = triangles;
        backMesh.RecalculateNormals();
        backMesh.RecalculateBounds();

        filter.sharedMesh = backMesh;

        Material mat = new Material(
            Shader.Find("Universal Render Pipeline/Lit") ??
            Shader.Find("Standard")
        );

        mat.color = rockColor;
        renderer.sharedMaterial = mat;
    }
}
