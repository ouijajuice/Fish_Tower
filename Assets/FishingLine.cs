using UnityEngine;

/// <summary>
/// this script draws a fishing line between the rod tip and the bobber using a LineRenderer component.
/// can probably be used for other things too, but it's specifically designed for fishing line in this context.
/// </summary>

[RequireComponent(typeof(LineRenderer))]
public class FishingLine : MonoBehaviour
{
    [Header("References")]
    public Transform rodTip;
    public Transform bobber;

    [Header("Line Settings")]
    [Tooltip("More segments makes the line smoother.")]
    public int segments = 12;
    [Tooltip("Higher value makes the line sag more (out of 1).")]
    public float sagAmount = 0.5f;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        // setting the position count to segments + 1 to account for the start and end points of the line
        lineRenderer.positionCount = segments + 1;
    }

    private void LateUpdate()
    {
        if (rodTip == null || bobber == null) return;

        DrawCurvedLine();
    }

    // draws a curved line between the rod tip and the bobber using a quadratic Bezier curve
    private void DrawCurvedLine()
    {
        Vector3 start = rodTip.position;
        Vector3 end = bobber.position;

        Vector3 midPoint = (start + end) / 2f;
        midPoint.y -= sagAmount;

        // iterate through each segment and calculate the position of the line using the Bezier curve formula
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;

            Vector3 point = Mathf.Pow(1 - t, 2) * start + 2 * (1 - t) * t * midPoint + Mathf.Pow(t, 2) * end;

            lineRenderer.SetPosition(i, point);
        }
    }
}