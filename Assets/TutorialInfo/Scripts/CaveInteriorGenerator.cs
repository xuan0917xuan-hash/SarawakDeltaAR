
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CaveInteriorGenerator : MonoBehaviour
{
    [Header("Interior Size")]
    public float width = 8.5f;
    public float height = 6.5f;
    public float depth = 5f;

    [Header("Rock Surface")]
    [Range(2, 20)] public int horizontalSegments = 10;
    [Range(2, 20)] public int verticalSegments = 8;
    public float roughness = 0.35f;

    [Header("Rock Appearance")]
    public Color rockColor = new Color(0.20f, 0.18f, 0.16f);

    [ContextMenu("Generate Cave Interior")]
    public void GenerateInterior()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Procedural Cave Interior";

        int columns = horizontalSegments + 1;
        int rows = verticalSegments + 1;

        Vector3[] vertices = new Vector3[columns * rows];
        int[] triangles = new int[horizontalSegments * verticalSegments * 6];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                float u = (float)x / horizontalSegments;
                float v = (float)y / verticalSegments;

                float px = (u - 0.5f) * width;
                float py = v * height - 0.5f;

                float edgeNoise =
                    Mathf.Sin(x * 2.1f + y * 1.7f) *
                    Mathf.Cos(y * 1.3f + x * 0.8f);

                float pz =
                    depth +
                    Mathf.Sin(x * 1.7f + y * 2.3f) * roughness +
                    edgeNoise * roughness;

                px += Mathf.Sin(y * 2.4f + x) * roughness * 0.35f;
                py += Mathf.Cos(x * 1.8f + y) * roughness * 0.35f;

                vertices[y * columns + x] = new Vector3(px, py, pz);
            }
        }

        int t = 0;

        for (int y = 0; y < verticalSegments; y++)
        {
            for (int x = 0; x < horizontalSegments; x++)
            {
                int a = y * columns + x;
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

        MeshFilter filter = GetComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.sharedMaterial = CreateRockMaterial();
    }

    Material CreateRockMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.name = "MAT_Cave_Interior";
        material.color = rockColor;

        return material;
    }
}
