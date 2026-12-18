using UnityEngine;

public class FlyThroughPoints : MonoBehaviour
{
    public Transform[] points;
    public float speed = 0.05f;
    public float reachDistance = 0.005f;

    private int currentPoint = 0;

    void Start()
    {
        if (points == null || points.Length < 2)
        {
            Debug.LogError("Assign at least 2 flight points!");
            enabled = false;
            return;
        }

        currentPoint = 0;
        transform.position = points[0].position;
    }

    void Update()
    {
        Transform target = points[currentPoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) <= reachDistance)
        {
            currentPoint++;

            if (currentPoint >= points.Length)
            {
                currentPoint = 0;
            }
        }
    }
}