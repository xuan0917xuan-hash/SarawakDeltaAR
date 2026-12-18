

using UnityEngine;
using System;

public class CaveLayerGenerator : MonoBehaviour
{
    [Header("Cave Depth")]
    public float firstLayerZ = 2.2f;
    public float layerSpacing = 2.2f;
    public float depthDirection = 1f;

    [Header("Layer Appearance")]
    [Range(0.65f, 0.95f)]
    public float shrinkPerLayer = 0.84f;

    public int layerCount = 3;

    [Header("Rock Material")]
    public Material rockMaterial;

    public Color rockColor =
        new Color(0.34f, 0.29f, 0.25f);

    [ContextMenu("Generate Layered Cave")]
    public void GenerateLayeredCave()
    {
        // Activate this object and its parent hierarchy
        Transform current = transform;

        while (current != null)
        {
            current.gameObject.SetActive(true);
            current = current.parent;
        }

        // Reset this generator's local transform
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        // Remove previous generated layers
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        Material mat = rockMaterial;

        if (mat == null)
        {
            Shader shader =
                Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader == null)
                shader = Shader.Find("Diffuse");

            if (shader == null)
            {
                Debug.LogError("No suitable rock shader found.");
                return;
            }

            mat = new Material(shader);
            mat.color = rockColor;
        }

        // Generate three complete arch layers
        for (int i = 0; i < layerCount; i++)
        {
            int layerNumber = i + 2;

            float sizeFactor =
                Mathf.Pow(shrinkPerLayer, i);

            float zPosition =
                depthDirection *
                (firstLayerZ + layerSpacing * i);

            CreateArchLayer(
                layerNumber,
                zPosition,
                sizeFactor,
                mat
            );
        }

        // Create a dark cave ending behind all arch layers
        CreateBackWall(mat);

        Debug.Log("Layered Cave generated successfully!");
    }

    void CreateArchLayer(
        int layerNumber,
        float zPosition,
        float factor,
        Material mat)
    {
        GameObject layerRoot =
            new GameObject(
                "Cave_Depth_Layer_0" + layerNumber
            );

        layerRoot.transform.SetParent(transform, false);
        layerRoot.transform.localPosition = Vector3.zero;

        Vector3[] positions =
        {
            new Vector3(-1.0f, 2.7f, 0),
            new Vector3( 0.0f, 3.0f, 0),
            new Vector3( 1.0f, 2.7f, 0),

            new Vector3(-1.65f, 1.8f, 0),
            new Vector3(-1.65f, 0.65f, 0),

            new Vector3( 1.65f, 1.8f, 0),
            new Vector3( 1.65f, 0.65f, 0)
        };

        Vector3[] scales =
        {
            new Vector3(1.35f, 0.9f, 1.4f),
            new Vector3(1.35f, 0.9f, 1.4f),
            new Vector3(1.35f, 0.9f, 1.4f),

            new Vector3(0.9f, 1.45f, 1.3f),
            new Vector3(0.95f, 1.3f, 1.3f),

            new Vector3(0.9f, 1.45f, 1.3f),
            new Vector3(0.95f, 1.3f, 1.3f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject rock =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere
                );

            rock.name =
                "Layer" + layerNumber +
                "_Rock_" + (i + 1).ToString("00");

            rock.transform.SetParent(
                layerRoot.transform, false
            );

            Vector3 p = positions[i];

            rock.transform.localPosition =
                new Vector3(
                    p.x * factor,
                    p.y * factor,
                    zPosition
                );

            System.Random rng =
                new System.Random(
                    layerNumber * 100 + i
                );

            rock.transform.localRotation =
                Quaternion.Euler(
                    rng.Next(-18, 19),
                    rng.Next(-20, 21),
                    rng.Next(-18, 19)
                );

            rock.transform.localScale =
                scales[i] * factor;

            Renderer rockRenderer =
                rock.GetComponent<Renderer>();

            rockRenderer.sharedMaterial = mat;

            MakeLowPoly(rock, layerNumber * 100 + i);
        }
    }

    void MakeLowPoly(GameObject rock, int seed)
    {
        MeshFilter filter =
            rock.GetComponent<MeshFilter>();

        Mesh source = filter.sharedMesh;

        Vector3[] vertices = source.vertices;
        int[] triangles = source.triangles;
        Vector2[] uvs = source.uv;

        System.Random rng = new System.Random(seed);

        // Slightly distort the original sphere
        for (int i = 0; i < vertices.Length; i++)
        {
            float variation =
                0.88f +
                (float)rng.NextDouble() * 0.24f;

            vertices[i] *= variation;
        }

        // Duplicate triangle vertices for flat shading
        Vector3[] flatVertices =
            new Vector3[triangles.Length];

        Vector2[] flatUVs =
            new Vector2[triangles.Length];

        int[] flatTriangles =
            new int[triangles.Length];

        for (int i = 0; i < triangles.Length; i++)
        {
            int vertexIndex = triangles[i];

            flatVertices[i] = vertices[vertexIndex];

            if (uvs.Length == vertices.Length)
                flatUVs[i] = uvs[vertexIndex];

            flatTriangles[i] = i;
        }

        Mesh mesh = new Mesh();

        mesh.name = "Irregular_LowPoly_Rock";
        mesh.vertices = flatVertices;
        mesh.triangles = flatTriangles;
        mesh.uv = flatUVs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        filter.sharedMesh = mesh;
    }

    void CreateBackWall(Material rockMat)
    {
        float finalZ =
            depthDirection *
            (firstLayerZ + layerSpacing * (layerCount - 1) + 1.8f);

        float finalScale =
            Mathf.Pow(shrinkPerLayer, layerCount - 1);

        GameObject backWall =
            GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

        backWall.name = "Cave_Dark_Back_Wall";

        backWall.transform.SetParent(transform, false);

        backWall.transform.localPosition =
            new Vector3(0, 1.35f * finalScale, finalZ);

        backWall.transform.localScale =
            new Vector3(
                2.4f * finalScale,
                3.0f * finalScale,
                0.2f
            );

        Renderer wallRenderer =
            backWall.GetComponent<Renderer>();

        Material darkMaterial =
            new Material(rockMat);

        darkMaterial.color =
            new Color(0.055f, 0.045f, 0.04f);

        wallRenderer.sharedMaterial = darkMaterial;
    }
}
