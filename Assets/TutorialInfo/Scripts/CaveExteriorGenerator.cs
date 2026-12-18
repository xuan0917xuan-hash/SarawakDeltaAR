

using UnityEngine;

public class CaveExteriorGenerator : MonoBehaviour
{
    [Header("Cave Shape")]
    public float archWidth = 4f;
    public float archHeight = 3.6f;
    public float rockDepth = 1.1f;
    public int topRockCount = 13;
    public int sideRockCount = 3;

    [Header("Rock Appearance")]
    public Vector3 rockSize = new Vector3(1.15f, 1.0f, 1.0f);
    public float irregularity = 0.28f;
    public Color rockColor = new Color(0.30f, 0.27f, 0.23f);

    [ContextMenu("Generate Irregular Cave Rocks")]
    public void GenerateCave()
    {
        // Remove only rocks created by this generator.
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("GeneratedRock_"))
            {
                if (Application.isEditor)
                    DestroyImmediate(child.gameObject);
                else
                    Destroy(child.gameObject);
            }
        }

        // Clear the old circular mesh from this object.
        MeshFilter oldFilter = GetComponent<MeshFilter>();
        if (oldFilter != null)
            oldFilter.sharedMesh = null;

        Material rockMaterial = CreateRockMaterial();

        int rockNumber = 0;

        // Top arch: uneven rocks arranged around the cave opening.
        for (int i = 0; i < topRockCount; i++)
        {
            float t = (float)i / (topRockCount - 1);
            float angle = Mathf.Lerp(0f, Mathf.PI, t);

            float x = -Mathf.Cos(angle) * archWidth;
            float y = 0.25f + Mathf.Sin(angle) * archHeight;

            x += Mathf.Sin(i * 2.3f) * 0.22f;
            y += Mathf.Sin(i * 1.7f) * 0.28f;

            Vector3 position = new Vector3(x, y, 0f);
            Vector3 scale = new Vector3(
                rockSize.x * RandomRange(i, 0.85f, 1.3f),
                rockSize.y * RandomRange(i + 20, 0.8f, 1.3f),
                rockDepth * RandomRange(i + 40, 0.8f, 1.2f)
            );

            CreateRock("GeneratedRock_" + rockNumber++, position, scale,
                rockMaterial, i);
        }

        // Left and right rock walls.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < sideRockCount; i++)
            {
                float y = -0.55f - i * 0.85f;
                float x = side * (archWidth + RandomRange(i + side * 10, -0.15f, 0.15f));

                Vector3 position = new Vector3(x, y, 0f);
                Vector3 scale = new Vector3(
                    rockSize.x * RandomRange(i + 60 + side, 0.85f, 1.2f),
                    rockSize.y * RandomRange(i + 80 + side, 0.9f, 1.3f),
                    rockDepth * RandomRange(i + 100 + side, 0.8f, 1.2f)
                );

                CreateRock("GeneratedRock_" + rockNumber++, position,
                    scale, rockMaterial, i + 30 + side);
            }
        }
    }

    void CreateRock(string rockName, Vector3 position, Vector3 scale,
        Material material, int seed)
    {
        GameObject rock = new GameObject(rockName);
        rock.transform.SetParent(transform, false);
        rock.transform.localPosition = position;
        rock.transform.localRotation = Quaternion.Euler(
            RandomRange(seed + 1, -12f, 12f),
            RandomRange(seed + 2, -18f, 18f),
            RandomRange(seed + 3, -15f, 15f)
        );
        rock.transform.localScale = scale;

        MeshFilter filter = rock.AddComponent<MeshFilter>();
        MeshRenderer renderer = rock.AddComponent<MeshRenderer>();

        filter.sharedMesh = CreateRockMesh(seed);
        renderer.sharedMaterial = material;
    }

    Mesh CreateRockMesh(int seed)
    {
        // A low-poly icosahedron, distorted to create an uneven rock.
        float golden = (1f + Mathf.Sqrt(5f)) / 2f;

        Vector3[] baseVertices =
        {
            new Vector3(-1, golden, 0), new Vector3(1, golden, 0),
            new Vector3(-1, -golden, 0), new Vector3(1, -golden, 0),
            new Vector3(0, -1, golden), new Vector3(0, 1, golden),
            new Vector3(0, -1, -golden), new Vector3(0, 1, -golden),
            new Vector3(golden, 0, -1), new Vector3(golden, 0, 1),
            new Vector3(-golden, 0, -1), new Vector3(-golden, 0, 1)
        };

        int[] triangles =
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
            1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
            4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
        };

        Vector3[] vertices = new Vector3[triangles.Length];
        int[] flatTriangles = new int[triangles.Length];

        for (int i = 0; i < triangles.Length; i++)
        {
            Vector3 direction = baseVertices[triangles[i]].normalized;

            float noise =
                Mathf.Sin(direction.x * 8f + seed) *
                Mathf.Cos(direction.y * 7f + seed * 0.7f) *
                Mathf.Sin(direction.z * 9f + seed * 0.3f);

            float radius = 1f + noise * irregularity;
            vertices[i] = direction * radius;
            flatTriangles[i] = i;
        }

        Mesh mesh = new Mesh();
        mesh.name = "Irregular Low Poly Rock";
        mesh.vertices = vertices;
        mesh.triangles = flatTriangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    Material CreateRockMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = rockColor;
        return material;
    }

    float RandomRange(int seed, float min, float max)
    {
        float value = Mathf.Abs(Mathf.Sin(seed * 12.9898f) * 43758.5453f);
        value = value - Mathf.Floor(value);
        return Mathf.Lerp(min, max, value);
    }
}
