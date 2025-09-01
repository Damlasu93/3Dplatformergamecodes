using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Waypoints (Assign 2 or 3)")]
    public Transform pointA;
    public Transform pointB;
    public Transform pointC; // optional

    [Header("Movement Settings")]
    public float speed = 0.5f;
    public float waitTimeAtPoints = 1f;

    [Tooltip("Distance considered 'arrived' at a waypoint.")]
    public float arriveThreshold = 0.01f;

    private List<Transform> waypoints = new List<Transform>();
    private int targetIndex = 0;   // current target
    private int direction = 1;     // +1 forward, -1 backward
    private bool waiting = false;
    private float waitTimer = 0f;

    void Start()
    {
        waypoints.Clear();
        if (pointA != null) waypoints.Add(pointA);
        if (pointB != null) waypoints.Add(pointB);
        if (pointC != null) waypoints.Add(pointC);

        if (waypoints.Count < 2)
        {
            Debug.LogError("[MovingPlatform] Please assign at least pointA and pointB.");
            enabled = false;
            return;
        }

        // Start at first waypoint
        transform.position = waypoints[0].position;
        targetIndex = 1;
        direction = 1;
    }

    void FixedUpdate()
    {
        if (waiting)
        {
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitTimeAtPoints)
            {
                waiting = false;
                waitTimer = 0f;

                // reached an end? flip direction
                if (targetIndex == 0) direction = 1;
                else if (targetIndex == waypoints.Count - 1) direction = -1;

                // move to next target
                targetIndex += direction;
            }
            return;
        }

        Transform target = waypoints[targetIndex];
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.fixedDeltaTime
        );

        // Check arrival
        if (Vector3.Distance(transform.position, target.position) <= arriveThreshold)
        {
            waiting = true;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var pts = new List<Transform>();
        if (pointA) pts.Add(pointA);
        if (pointB) pts.Add(pointB);
        if (pointC) pts.Add(pointC);

        Gizmos.color = Color.yellow;
        for (int i = 0; i < pts.Count - 1; i++)
        {
            Gizmos.DrawLine(pts[i].position, pts[i + 1].position);
        }
    }
#endif
}
