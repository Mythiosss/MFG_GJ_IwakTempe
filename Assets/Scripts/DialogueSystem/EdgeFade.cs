using UnityEngine;
using UnityEngine.UI;

public class EdgeFade : BaseMeshEffect
{
    [SerializeField] [Range(0.05f, 1f)] private float reach = 0.7f;
    [SerializeField] [Range(2, 64)] private int steps = 24;

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;

        UIVertex source = default;
        vh.PopulateUIVertex(ref source, 0);
        Rect rect = graphic.rectTransform.rect;
        vh.Clear();

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float x = Mathf.Lerp(rect.xMin, rect.xMax, t);
            Color32 color = source.color;
            color.a = (byte)(color.a * (1f - Mathf.SmoothStep(0f, 1f, t / reach)));

            vh.AddVert(new Vector3(x, rect.yMin), color, source.uv0);
            vh.AddVert(new Vector3(x, rect.yMax), color, source.uv0);

            if (i == 0) continue;
            int k = i * 2;
            vh.AddTriangle(k - 2, k - 1, k + 1);
            vh.AddTriangle(k - 2, k + 1, k);
        }
    }
}