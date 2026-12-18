
using UnityEngine;

public class WindCaveRotate : MonoBehaviour
{
    [Header("Auto Rotation Settings")]
    public float rotationSpeed = 20f;

    [Header("Rotation Control")]
    public bool isRotating = false;

    void Update()
    {
        // Only rotate when rotation mode is enabled
        if (!isRotating)
            return;

        // Rotate the Wind Cave model around its local Y axis
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }

    // Connect this method to the Rotate Button
    public void ToggleRotation()
    {
        isRotating = !isRotating;

        Debug.Log(
            "Wind Cave Rotation: " +
            (isRotating ? "ON" : "OFF")
        );
    }
}
