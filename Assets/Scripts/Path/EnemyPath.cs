using UnityEngine;

public class EnemyPath : MonoBehaviour
{
    public string id = "main";
    public Color gizmoColor = Color.yellow;

    Vector3[] points;
    float[] cumulative;                    // накопленная длина до каждой точки

    public float Length { get; private set; }
    public Vector3 StartPoint => points[0];

    void Awake()
    {
        Build();
        PathRegistry.Register(this);
    }

    void OnDestroy() => PathRegistry.Unregister(this);

    void Build()
    {
        int n = transform.childCount;
        if (n < 2) { Debug.LogError($"Path '{id}': нужно минимум 2 точки", this); return; }

        points = new Vector3[n];
        cumulative = new float[n];
        for (int i = 0; i < n; i++)
        {
            points[i] = transform.GetChild(i).position;
            if (i > 0) cumulative[i] = cumulative[i - 1] + Vector3.Distance(points[i - 1], points[i]);
        }
        Length = cumulative[n - 1];
    }

    /// Позиция на пути по пройденной дистанции + направление движения.
    public Vector3 GetPoint(float distance, out Vector3 direction)
    {
        distance = Mathf.Clamp(distance, 0f, Length);

        int idx = System.Array.BinarySearch(cumulative, distance);
        if (idx < 0) idx = ~idx;                          // первая точка, до которой накопленная длина >= distance
        idx = Mathf.Clamp(idx, 1, points.Length - 1);

        float segStart = cumulative[idx - 1];
        float segLen = cumulative[idx] - segStart;
        float t = segLen > 0f ? (distance - segStart) / segLen : 0f;

        Vector3 a = points[idx - 1], b = points[idx];
        direction = (b - a).normalized;
        return Vector3.Lerp(a, b, t);
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 p = transform.GetChild(i).position;
            Gizmos.DrawSphere(p, 0.2f);
            if (i > 0) Gizmos.DrawLine(transform.GetChild(i - 1).position, p);
            UnityEditor.Handles.Label(p + Vector3.up * 0.4f, $"{id}:{i}");
        }
    }
#endif
}
