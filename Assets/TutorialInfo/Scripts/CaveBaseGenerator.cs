
using UnityEngine;
using System.Collections.Generic;

public class CaveBaseGenerator : MonoBehaviour
{
    [Header("Base Position")]
    public float baseCenterX = 0f;
    public float baseCenterY = 0f;
    public float baseCenterZ = 4.4f;

    [Header("Base Dimensions")]
    public float baseWidth = 7.5f;
    public float baseDepth = 9f;
    public float baseThickness = 0.8f;

    [Range(12, 48)]
    public int edgeSegments = 32;

    [Range(0f, 0.15f)]
    public float edgeIrregularity = 0.06f;

    [Header("Rock Layer Shape")]
    public float middleLayerWidth = 1.035f;
    public float lowerLayerWidth = 0.94f;

    [Header("Base Colors")]
    public Color sandColor =
        new Color(0.85f, 0.65f, 0.40f);

    public Color upperRockColor =
        new Color(0.68f, 0.44f, 0.29f);

    public Color middleRockColor =
        new Color(0.55f, 0.34f, 0.22f);

    public Color darkRockColor =
        new Color(0.34f, 0.20f, 0.13f);

    [Header("Custom Materials")]
    public Material sandMaterial;
    public Material upperRockMaterial;
    public Material middleRockMaterial;
    public Material darkRockMaterial;

    [Header("Mesh Settings")]
    public bool addMeshCollider = true;

    private const string GENERATED_NAME =
        "__GENERATED_CAVE_BASE__";

    private readonly List<Material> generatedMaterials =
        new List<Material>();

    [ContextMenu("Generate Cave Base")]
    public void GenerateCaveBase()
    {
        RemoveOldBase();
        ClearGeneratedMaterials();

        baseWidth = Mathf.Max(1f, baseWidth);
        baseDepth = Mathf.Max(1f, baseDepth);
        baseThickness = Mathf.Max(0.1f, baseThickness);

        edgeSegments = Mathf.Clamp(
            edgeSegments, 12, 48
        );

        Material sand = GetMaterial(
            sandMaterial, sandColor
        );

        Material upperRock = GetMaterial(
            upperRockMaterial, upperRockColor
        );

        Material middleRock = GetMaterial(
            middleRockMaterial, middleRockColor
        );

        Material darkRock = GetMaterial(
            darkRockMaterial, darkRockColor
        );

        if (sand == null || upperRock == null ||
            middleRock == null || darkRock == null)
        {
            Debug.LogError(
                "Unable to create base materials."
            );
            return;
        }

        // Generate complete oval base
        Vector3[][] rings = CreateBaseRings();

        // Generate double-sided mesh
        Mesh mesh = CreateBaseMesh(rings);

        GameObject baseObject =
            new GameObject(GENERATED_NAME);

        baseObject.transform.SetParent(transform, false);

        baseObject.transform.localPosition =
            new Vector3(
                baseCenterX,
                baseCenterY,
                baseCenterZ
            );

        baseObject.transform.localRotation =
            Quaternion.identity;

        baseObject.transform.localScale =
            Vector3.one;

        MeshFilter meshFilter =
            baseObject.AddComponent<MeshFilter>();

        MeshRenderer meshRenderer =
            baseObject.AddComponent<MeshRenderer>();

        meshFilter.sharedMesh = mesh;

        meshRenderer.sharedMaterials =
            new Material[]
            {
                sand,
                upperRock,
                middleRock,
                darkRock
            };

        // Add collision support
        if (addMeshCollider)
        {
            MeshCollider meshCollider =
                baseObject.AddComponent<MeshCollider>();

            meshCollider.sharedMesh = mesh;
        }

        Debug.Log(
            "360 Degree Cave Base Generated Successfully!"
        );
    }

    // Generate irregular oval rings
    Vector3[][] CreateBaseRings()
    {
        Vector3[][] rings = new Vector3[5][];

        float[] heights =
        {
            0f,
            -baseThickness * 0.22f,
            -baseThickness * 0.48f,
            -baseThickness * 0.76f,
            -baseThickness
        };

        float[] widths =
        {
            1f,
            middleLayerWidth,
            middleLayerWidth * 0.97f,
            lowerLayerWidth,
            lowerLayerWidth * 0.94f
        };

        System.Random rng = new System.Random(2026);

        float[] noise = new float[edgeSegments];

        for (int i = 0; i < edgeSegments; i++)
        {
            noise[i] =
                1f +
                ((float)rng.NextDouble() * 2f - 1f)
                * edgeIrregularity;
        }

        for (int layer = 0; layer < 5; layer++)
        {
            rings[layer] = new Vector3[edgeSegments];

            for (int i = 0; i < edgeSegments; i++)
            {
                float angle =
                    (i / (float)edgeSegments)
                    * Mathf.PI * 2f;

                float x =
                    Mathf.Cos(angle)
                    * (baseWidth * 0.5f)
                    * widths[layer]
                    * noise[i];

                float z =
                    Mathf.Sin(angle)
                    * (baseDepth * 0.5f)
                    * widths[layer]
                    * noise[i];

                rings[layer][i] =
                    new Vector3(x, heights[layer], z);
            }
        }

        return rings;
    }

    // Build complete base mesh
    Mesh CreateBaseMesh(Vector3[][] rings)
    {
        List<Vector3> vertices =
            new List<Vector3>();

        List<int>[] triangles =
            new List<int>[4];

        for (int i = 0; i < 4; i++)
            triangles[i] = new List<int>();

        // 1. Sandy top surface
        Vector3 center = Vector3.zero;

        for (int i = 0; i < edgeSegments; i++)
        {
            int next = (i + 1) % edgeSegments;

            AddDoubleSidedTriangle(
                vertices,
                triangles[0],
                center,
                rings[0][next],
                rings[0][i],
                Vector3.up
            );
        }

        // 2. Complete rocky side walls
        for (int layer = 0; layer < 4; layer++)
        {
            int materialIndex;

            if (layer == 0)
                materialIndex = 1;
            else if (layer == 1)
                materialIndex = 2;
            else
                materialIndex = 3;

            for (int i = 0; i < edgeSegments; i++)
            {
                int next = (i + 1) % edgeSegments;

                Vector3 a = rings[layer][i];
                Vector3 b = rings[layer][next];

                Vector3 c = rings[layer + 1][i];
                Vector3 d = rings[layer + 1][next];

                Vector3 outward =
                    new Vector3(
                        (a.x + b.x + c.x + d.x) * 0.25f,
                        0f,
                        (a.z + b.z + c.z + d.z) * 0.25f
                    ).normalized;

                if ((i + layer) % 2 == 0)
                {
                    AddDoubleSidedTriangle(
                        vertices,
                        triangles[materialIndex],
                        a, c, b, outward
                    );

                    AddDoubleSidedTriangle(
                        vertices,
                        triangles[materialIndex],
                        b, c, d, outward
                    );
                }
                else
                {
                    AddDoubleSidedTriangle(
                        vertices,
                        triangles[materialIndex],
                        a, c, d, outward
                    );

                    AddDoubleSidedTriangle(
                        vertices,
                        triangles[materialIndex],
                        a, d, b, outward
                    );
                }
            }
        }

        // 3. Complete bottom surface
        Vector3 bottomCenter =
            new Vector3(0f, -baseThickness, 0f);

        for (int i = 0; i < edgeSegments; i++)
        {
            int next = (i + 1) % edgeSegments;

            AddDoubleSidedTriangle(
                vertices,
                triangles[3],
                bottomCenter,
                rings[4][i],
                rings[4][next],
                Vector3.down
            );
        }

        // Build final mesh
        Mesh mesh = new Mesh();

        mesh.name = "LowPoly_Cave_Base_360";

        mesh.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;

        mesh.SetVertices(vertices);

        mesh.subMeshCount = 4;

        for (int i = 0; i < 4; i++)
        {
            mesh.SetTriangles(triangles[i], i);
        }

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    // Generate front and back faces
    void AddDoubleSidedTriangle(
        List<Vector3> vertices,
        List<int> triangles,
        Vector3 a,
        Vector3 b,
        Vector3 c,
        Vector3 expectedNormal)
    {
        Vector3 normal =
            Vector3.Cross(b - a, c - a);

        // Correct front face direction
        if (Vector3.Dot(normal, expectedNormal) < 0f)
        {
            Vector3 temp = b;
            b = c;
            c = temp;
        }

        // Front face
        int frontStart = vertices.Count;

        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);

        triangles.Add(frontStart);
        triangles.Add(frontStart + 1);
        triangles.Add(frontStart + 2);

        // Back face
        int backStart = vertices.Count;

        vertices.Add(a);
        vertices.Add(c);
        vertices.Add(b);

        triangles.Add(backStart);
        triangles.Add(backStart + 1);
        triangles.Add(backStart + 2);
    }

    // Create or use assigned material
    Material GetMaterial(
        Material existing,
        Color color)
    {
        if (existing != null)
            return existing;

        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Diffuse");

        if (shader == null)
            return null;

        Material material = new Material(shader);

        material.color = color;

        generatedMaterials.Add(material);

        return material;
    }

    // Remove previously generated base only
    void RemoveOldBase()
    {
        Transform oldBase =
            transform.Find(GENERATED_NAME);

        if (oldBase == null)
            return;

        MeshFilter filter =
            oldBase.GetComponent<MeshFilter>();

        if (filter != null && filter.sharedMesh != null)
        {
            DestroyGeneratedObject(filter.sharedMesh);
        }

        DestroyGeneratedObject(oldBase.gameObject);
    }

    // Clean generated materials
    void ClearGeneratedMaterials()
    {
        foreach (Material material in generatedMaterials)
        {
            if (material != null)
                DestroyGeneratedObject(material);
        }

        generatedMaterials.Clear();
    }

    void DestroyGeneratedObject(Object obj)
    {
        if (Application.isPlaying)
            Destroy(obj);
        else
            DestroyImmediate(obj);
    }
}
