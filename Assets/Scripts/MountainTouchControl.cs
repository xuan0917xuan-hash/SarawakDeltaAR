
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class MountainTouchControl : MonoBehaviour
{
    public float rotationSpeed = 0.2f;
    public float zoomSpeed = 0.005f;
    public float minZoom = 0.5f;
    public float maxZoom = 2f;

    private Vector3 startingScale;
    private Quaternion startingRotation;
    private float currentRotation;
    private float zoomFactor = 1f;
    private float previousPinchDistance;

    private Vector2 lastMousePosition;

    void Start()
    {
        startingScale = transform.localScale;
        startingRotation = transform.localRotation;
    }

    void Update()
    {
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.isPressed)
        {
            HandleTouch();
        }
        else
        {
            HandleMouse();
        }
    }

    void HandleMouse()
    {
        if (Mouse.current == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        if (Mouse.current.leftButton.wasPressedThisFrame)
            lastMousePosition = mousePosition;

        if (Mouse.current.leftButton.isPressed)
        {
            float deltaX = mousePosition.x - lastMousePosition.x;

            currentRotation -= deltaX * rotationSpeed;
            ApplyRotation();

            lastMousePosition = mousePosition;
        }
    }

    void HandleTouch()
    {
        var touches = Touchscreen.current.touches;

        if (touches[0].press.isPressed &&
            touches[1].press.isPressed)
        {
            Vector2 pos1 = touches[0].position.ReadValue();
            Vector2 pos2 = touches[1].position.ReadValue();

            float distance = Vector2.Distance(pos1, pos2);

            if (previousPinchDistance > 0f)
            {
                float difference = distance - previousPinchDistance;

                zoomFactor += difference * zoomSpeed;
                zoomFactor = Mathf.Clamp(zoomFactor, minZoom, maxZoom);

                transform.localScale = startingScale * zoomFactor;
            }

            previousPinchDistance = distance;
        }
        else
        {
            previousPinchDistance = 0f;

            if (touches[0].press.isPressed)
            {
                Vector2 delta = touches[0].delta.ReadValue();

                currentRotation -= delta.x * rotationSpeed;
                ApplyRotation();
            }
        }
    }

    void ApplyRotation()
    {
        transform.localRotation =
            startingRotation * Quaternion.Euler(0f, currentRotation, 0f);
    }
}
