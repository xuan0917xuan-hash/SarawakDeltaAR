using UnityEngine;

public class FairyCaveZoom : MonoBehaviour
{
    public float zoomMultiplier = 1.5f;

    private Vector3 originalScale;
    private bool isZoomed = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void ZoomButtonClick()
    {
        if (!isZoomed)
        {
            transform.localScale = originalScale * zoomMultiplier;
            isZoomed = true;
        }
        else
        {
            transform.localScale = originalScale;
            isZoomed = false;
        }
    }
}