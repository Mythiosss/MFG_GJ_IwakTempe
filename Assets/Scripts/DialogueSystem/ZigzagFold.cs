using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZigzagFold : BaseMeshEffect
{
    [SerializeField] private int minSegments = 4;
    [SerializeField] private int maxSegments = 9;
    [SerializeField] private float maxAngle = 80f;
    [SerializeField] [Range(0f, 1f)] private float pivot;
    [SerializeField] [Range(0f, 1f)] private float randomness = 1f;
    [SerializeField] [Range(0f, 1f)] private float fold;

    private static readonly List<UIVertex> input = new List<UIVertex>();
    private static readonly List<UIVertex> output = new List<UIVertex>();
    private static readonly List<UIVertex> polygon = new List<UIVertex>();
    private static readonly List<UIVertex> clipped = new List<UIVertex>();

    private float[] edges;
    private float[] heights;
    private int count;

    public float Fold
    {
        get => fold;
        set
        {
            fold = Mathf.Clamp01(value);
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public void Shuffle()
    {
        BuildShape();
        if (graphic != null) graphic.SetVerticesDirty();
    }

    private void BuildShape()
    {
        int max = Mathf.Max(2, maxSegments);
        count = Random.Range(Mathf.Clamp(minSegments, 2, max), max + 1);

        if (edges == null || edges.Length < max + 1)
        {
            edges = new float[max + 1];
            heights = new float[max + 1];
        }

        float total = 0f;
        edges[0] = 0f;
        for (int i = 1; i <= count; i++)
        {
            total += Mathf.Lerp(1f, Random.Range(0.25f, 1.75f), randomness);
            edges[i] = total;
        }

        for (int i = 0; i <= count; i++)
        {
            edges[i] /= total;
            float size = Mathf.Lerp(1f, Random.Range(0.15f, 1.6f), randomness);
            heights[i] = (i % 2 == 0 ? size : -size);
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        Rect rect = graphic.rectTransform.rect;
        if (!IsActive() || fold <= 0f || rect.width <= 0f) return;
        if (edges == null) BuildShape();

        float angle = fold * maxAngle * Mathf.Deg2Rad;
        float squash = Mathf.Cos(angle);
        float rise = rect.width / count * Mathf.Sin(angle) * 0.5f;
        float pivotX = Mathf.Lerp(rect.xMin, rect.xMax, pivot);

        vh.GetUIVertexStream(input);
        output.Clear();

        for (int t = 0; t + 2 < input.Count; t += 3)
        {
            for (int s = 0; s < count; s++)
            {
                polygon.Clear();
                polygon.Add(input[t]);
                polygon.Add(input[t + 1]);
                polygon.Add(input[t + 2]);

                Clip(polygon, s == 0 ? float.MinValue : rect.xMin + edges[s] * rect.width, true);
                Clip(polygon, s == count - 1 ? float.MaxValue : rect.xMin + edges[s + 1] * rect.width, false);

                for (int k = 1; k + 1 < polygon.Count; k++)
                {
                    output.Add(Bend(polygon[0], rect, s, pivotX, squash, rise));
                    output.Add(Bend(polygon[k], rect, s, pivotX, squash, rise));
                    output.Add(Bend(polygon[k + 1], rect, s, pivotX, squash, rise));
                }
            }
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(output);
    }

    private UIVertex Bend(UIVertex v, Rect rect, int strip, float pivotX, float squash, float rise)
    {
        Vector3 p = v.position;
        float along = (p.x - rect.xMin) / rect.width;
        float local = Mathf.InverseLerp(edges[strip], edges[strip + 1], along);

        p.y += Mathf.Lerp(heights[strip], heights[strip + 1], local) * rise;
        p.x = pivotX + (p.x - pivotX) * squash;
        v.position = p;
        return v;
    }

    private static void Clip(List<UIVertex> poly, float x, bool keepRight)
    {
        clipped.Clear();

        for (int i = 0; i < poly.Count; i++)
        {
            UIVertex a = poly[i];
            UIVertex b = poly[(i + 1) % poly.Count];
            bool aIn = keepRight ? a.position.x >= x : a.position.x <= x;
            bool bIn = keepRight ? b.position.x >= x : b.position.x <= x;

            if (aIn) clipped.Add(a);
            if (aIn != bIn)
            {
                float t = (x - a.position.x) / (b.position.x - a.position.x);
                clipped.Add(Lerp(a, b, t));
            }
        }

        poly.Clear();
        poly.AddRange(clipped);
    }

    private static UIVertex Lerp(UIVertex a, UIVertex b, float t)
    {
        UIVertex v = a;
        v.position = Vector3.Lerp(a.position, b.position, t);
        v.color = Color32.Lerp(a.color, b.color, t);
        v.uv0 = Vector4.Lerp(a.uv0, b.uv0, t);
        v.uv1 = Vector4.Lerp(a.uv1, b.uv1, t);
        return v;
    }
}