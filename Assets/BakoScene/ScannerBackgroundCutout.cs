
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ScannerBackgroundCutout : BaseMeshEffect
{
    public RectTransform scanWindow;

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || scanWindow == null)
            return;

        RectTransform rt = graphic.rectTransform;
        Rect r = rt.rect;

        Vector3[] corners = new Vector3[4];
        scanWindow.GetWorldCorners(corners);

        Vector3 min = rt.InverseTransformPoint(corners[0]);
        Vector3 max = rt.InverseTransformPoint(corners[2]);

        float x1 = Mathf.Clamp(min.x, r.xMin, r.xMax);
        float x2 = Mathf.Clamp(max.x, r.xMin, r.xMax);
        float y1 = Mathf.Clamp(min.y, r.yMin, r.yMax);
        float y2 = Mathf.Clamp(max.y, r.yMin, r.yMax);

        vh.Clear();

        AddQuad(vh, r.xMin, r.yMin, r.xMax, y1, r);
        AddQuad(vh, r.xMin, y2, r.xMax, r.yMax, r);
        AddQuad(vh, r.xMin, y1, x1, y2, r);
        AddQuad(vh, x2, y1, r.xMax, y2, r);
    }

    void AddQuad(VertexHelper vh, float x1, float y1,
                 float x2, float y2, Rect r)
    {
        int i = vh.currentVertCount;

        AddVertex(vh, x1, y1, r);
        AddVertex(vh, x1, y2, r);
        AddVertex(vh, x2, y2, r);
        AddVertex(vh, x2, y1, r);

        vh.AddTriangle(i, i + 1, i + 2);
        vh.AddTriangle(i, i + 2, i + 3);
    }

    void AddVertex(VertexHelper vh, float x, float y, Rect r)
    {
        UIVertex v = UIVertex.simpleVert;
        v.position = new Vector3(x, y, 0);
        v.color = graphic.color;
        v.uv0 = new Vector2(
            (x - r.xMin) / r.width,
            (y - r.yMin) / r.height
        );

        vh.AddVert(v);
    }
}
