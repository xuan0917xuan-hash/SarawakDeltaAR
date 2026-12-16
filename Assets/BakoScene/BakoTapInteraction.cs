
using UnityEngine;
using UnityEngine.EventSystems;

public class BakoTapInteraction : MonoBehaviour
{
    public float tapThreshold = 15f;
    public float maxTapDuration = 0.35f;

    private Vector2 startPosition;
    private float startTime;
    private bool validTap;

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

    void HandleTouch()
    {
        // Cancel tap when using multiple fingers
        if (Input.touchCount > 1)
        {
            validTap = false;
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            startPosition = touch.position;
            startTime = Time.unscaledTime;

            validTap = EventSystem.current == null ||
                !EventSystem.current.IsPointerOverGameObject(
                    touch.fingerId
                );
        }

        if (Vector2.Distance(startPosition, touch.position)
            > tapThreshold)
        {
            validTap = false;
        }

        if (touch.phase == TouchPhase.Ended)
        {
            if (validTap &&
                Time.unscaledTime - startTime <= maxTapDuration)
            {
                DetectRock(touch.position);
            }

            validTap = false;
        }

        if (touch.phase == TouchPhase.Canceled)
        {
            validTap = false;
        }
    }

    void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPosition = Input.mousePosition;
            startTime = Time.unscaledTime;

            validTap = EventSystem.current == null ||
                !EventSystem.current.IsPointerOverGameObject();
        }

        if (Vector2.Distance(
            startPosition, Input.mousePosition) > tapThreshold)
        {
            validTap = false;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (validTap &&
                Time.unscaledTime - startTime <= maxTapDuration)
            {
                DetectRock(Input.mousePosition);
            }

            validTap = false;
        }
    }

    void DetectRock(Vector2 screenPosition)
    {
        Camera activeCamera = Camera.main;

        if (activeCamera == null)
        {
            return;
        }

        Ray ray = activeCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SeaStackRockClick seaStack =
                hit.collider.GetComponentInParent<SeaStackRockClick>();

            if (seaStack != null)
            {
                seaStack.OpenPanel();
                return;
            }

            SandstoneCliffRockClick cliff =
                hit.collider.GetComponentInParent<SandstoneCliffRockClick>();

            if (cliff != null)
            {
                cliff.OpenPanel();
            }
        }
    }
}
