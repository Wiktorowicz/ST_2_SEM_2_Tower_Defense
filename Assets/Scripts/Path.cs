
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Path : MonoBehaviour
{
    public Transform[] waypoints;

    [Header("Path Visual")]
    [SerializeField] private Color pathColor = Color.green;
    [SerializeField] private float lineWidth = 0.12f;
    [SerializeField] private int sortingOrder = 5;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        DrawPath();
    }

    private void OnValidate()
    {
        lineRenderer = GetComponent<LineRenderer>();

        if (lineRenderer != null)
            DrawPath();
    }

    private void DrawPath()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        lineRenderer.positionCount = waypoints.Length;
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = pathColor;
        lineRenderer.endColor = pathColor;
        lineRenderer.sortingOrder = sortingOrder;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] != null)
                lineRenderer.SetPosition(i, waypoints[i].position);
        }
    }

    private void LateUpdate()
    {
        DrawPath();
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] != null && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }
    }
}
