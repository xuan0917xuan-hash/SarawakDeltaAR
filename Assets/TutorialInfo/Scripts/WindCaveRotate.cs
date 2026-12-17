
using UnityEngine;
using UnityEngine.InputSystem;

public class WindCaveRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 0.25f;

    private Vector3 pivotLocal;

    void Start()
    {
        CalculateModelCenter();
    }

    void CalculateModelCenter()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0)
        {
            pivotLocal = Vector3.zero;
            Debug.LogWarning("Wind Cave: No renderers found.");
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        pivotLocal = transform.InverseTransformPoint(
            bounds.center
        );
    }

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        // Mouse input for Unity Editor
        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            if (delta.sqrMagnitude > 0.01f)
            {
                RotateModel(delta);
            }
        }
#endif

#if UNITY_ANDROID || UNITY_IOS
        // Touch input for mobile devices
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.isPressed)
            {
                Vector2 delta = touch.delta.ReadValue();

                if (delta.sqrMagnitude > 0.01f)
                {
                    RotateModel(delta);
                }
            }
        }
#endif
    }

    void RotateModel(Vector2 delta)
    {
        Vector3 pivot =
            transform.TransformPoint(pivotLocal);

        Vector3 upAxis = transform.parent != null
            ? transform.parent.up
            : Vector3.up;

        transform.RotateAround(
            pivot,
            upAxis,
            -delta.x * rotationSpeed
        );

        pivot = transform.TransformPoint(pivotLocal);

        transform.RotateAround(
            pivot,
            transform.right,
            delta.y * rotationSpeed
        );
    }
}
