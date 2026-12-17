
using UnityEngine;

public class BakoWaterAnimation : MonoBehaviour
{
    public float waveSpeed = 1.5f;
    public float waveAmount = 0.03f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        float wave = 1f + Mathf.Sin(Time.time * waveSpeed) * waveAmount;

        transform.localScale = new Vector3(
            originalScale.x * wave,
            originalScale.y,
            originalScale.z * wave
        );
    }
}
