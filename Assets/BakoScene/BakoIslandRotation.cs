
using UnityEngine;
using UnityEngine.EventSystems;

public class BakoIslandRotation : MonoBehaviour
{
    public float rotationSpeed = 0.5f;
    public float zoomSpeed = 0.5f;
    public float touchZoomSpeed = 0.005f;
    public float minZoom = 0.7f;
    public float maxZoom = 1.8f;

    private Vector3 lastMousePosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;

    private bool mouseDragging;
    private bool touchStartedOverUI;

    void Start()
    {
        initialRotation = transform.localRotation;
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            HandleTouch();
        }
        else
        {
            HandleMouse();
        }
    }

    // Computer controls
    void HandleMouse()
    {
        bool overUI = EventSystem.current != null &&
                      EventSystem.current.IsPointerOverGameObject();

        if (Input.GetMouseButtonDown(1))
        {
            mouseDragging = !overUI;
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            mouseDragging = false;
        }

        if (Input.GetMouseButton(1) && mouseDragging)
        {
            float mouseX =
                Input.mousePosition.x - lastMousePosition.x;

            transform.Rotate(
                Vector3.up,
                -mouseX * rotationSpeed,
                Space.Self
            );

            lastMousePosition = Input.mousePosition;
        }

        if (!overUI)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if (scroll != 0f)
            {
                ApplyZoom(scroll * zoomSpeed);
            }
        }
    }

    // Mobile touch controls
    void HandleTouch()
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            touchStartedOverUI =
                EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject(
                    touch.fingerId
                );
        }

        if (touchStartedOverUI)
        {
            return;
        }

        // One-finger rotation
        if (Input.touchCount == 1)
        {
            if (touch.phase == TouchPhase.Moved)
            {
                transform.Rotate(
                    Vector3.up,
                    -touch.deltaPosition.x * rotationSpeed,
                    Space.Self
                );
            }
        }

        // Two-finger pinch zoom
        else if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(
                    touch1.fingerId) ||
                 EventSystem.current.IsPointerOverGameObject(
                    touch2.fingerId)))
            {
                return;
            }

            if (touch1.phase == TouchPhase.Began ||
                touch2.phase == TouchPhase.Began)
            {
                return;
            }

            Vector2 previousTouch1 =
                touch1.position - touch1.deltaPosition;

            Vector2 previousTouch2 =
                touch2.position - touch2.deltaPosition;

            float previousDistance = Vector2.Distance(
                previousTouch1,
                previousTouch2
            );

            float currentDistance = Vector2.Distance(
                touch1.position,
                touch2.position
            );

            float difference =
                currentDistance - previousDistance;

            ApplyZoom(difference * touchZoomSpeed);
        }
    }

    // Shared zoom function
    void ApplyZoom(float amount)
    {
        float newScale = transform.localScale.x + amount;

        newScale = Mathf.Clamp(
            newScale,
            minZoom,
            maxZoom
        );

        transform.localScale = Vector3.one * newScale;
    }

    // Rotate button
    public void RotateIsland()
    {
        transform.Rotate(Vector3.up, 45f, Space.Self);
    }

    // Zoom button
    public void ZoomIsland()
    {
        float newScale = transform.localScale.x + 0.2f;

        if (newScale > maxZoom)
        {
            newScale = minZoom;
        }

        transform.localScale = Vector3.one * newScale;
    }

    // Reset button
    public void ResetView()
    {
        transform.localRotation = initialRotation;
        transform.localScale = initialScale;
    }
}
