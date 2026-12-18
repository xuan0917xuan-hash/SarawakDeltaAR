
using UnityEngine;

public class WindCaveZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomStep = 1.15f;
    public float minZoom = 0.25f;
    public float maxZoom = 4f;
    public float zoomSpeed = 6f;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private float currentZoom = 1f;

    void Start()
    {
        // Store the original model size
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        // Smooth zoom animation
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-zoomSpeed * Time.deltaTime)
        );
    }

    public void ZoomIn()
    {
        // Increase model size
        currentZoom = Mathf.Clamp(
            currentZoom * zoomStep,
            minZoom,
            maxZoom
        );

        UpdateTargetScale();

        Debug.Log("Wind Cave Zoom In: " + currentZoom);
    }

    public void ZoomOut()
    {
        // Decrease model size
        currentZoom = Mathf.Clamp(
            currentZoom / zoomStep,
            minZoom,
            maxZoom
        );

        UpdateTargetScale();

        Debug.Log("Wind Cave Zoom Out: " + currentZoom);
    }

    public void ResetZoom()
    {
        // Restore original model size
        currentZoom = 1f;
        UpdateTargetScale();

        Debug.Log("Wind Cave Zoom Reset");
    }

    void UpdateTargetScale()
    {
        targetScale = originalScale * currentZoom;
    }
}
