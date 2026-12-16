using UnityEngine;
using UnityEngine.EventSystems;

public class FairyCaveRotation : MonoBehaviour
{
    public float rotationSpeed = 0.2f;

    void Update()
    {
        // Rotate using touch input on Android
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return;

                float rotation = -touch.deltaPosition.x * rotationSpeed;
                transform.Rotate(0f, rotation, 0f, Space.Self);
            }
        }

        // Rotate using mouse for testing in Unity
        if (Input.touchCount == 0 && Input.GetMouseButton(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            float rotation = -Input.GetAxis("Mouse X") * rotationSpeed * 10f;
            transform.Rotate(0f, rotation, 0f, Space.Self);
        }
    }

    // Called when the Rotate button is clicked
    public void RotateButtonClick()
    {
        transform.Rotate(0f, 45f, 0f, Space.Self);
    }
}