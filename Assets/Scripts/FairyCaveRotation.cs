using UnityEngine;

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
                float rotation = -touch.deltaPosition.x * rotationSpeed;

                transform.Rotate(0f, rotation, 0f, Space.Self);
            }
        }

        // Rotate using the mouse for testing in Unity
        if (Input.GetMouseButton(0))
        {
            float rotation = -Input.GetAxis("Mouse X") * rotationSpeed * 10f;

            transform.Rotate(0f, rotation, 0f, Space.Self);
        }
    }
}