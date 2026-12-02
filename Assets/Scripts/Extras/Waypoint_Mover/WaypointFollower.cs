using System;
using System.Collections.Generic;
using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    [Header("Waypoint")]
    [SerializeField] private Rigidbody rb;

    [Header("Waypoint")]
    [SerializeField] private List<Transform> waypoints = new();
    [SerializeField] private Transform target;
    [SerializeField] private int targetIndex = 0;

    [Header("Movement")]
    [SerializeField] private bool isMoving;
    [SerializeField] private int direction;
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float distanceTreshold = 0.1f;

    [Header("Rotation")]
    [SerializeField] private bool needRotation = true;
    [SerializeField] float rotationSpeed = 8f;


    public event Action<WaypointFollower> OnWaypointsCompleted;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
    }

    public void Initialize(List<Transform> waypoints)
    {
        this.waypoints = waypoints;
    }

    public void Set(int direction, int startIndex, bool isMoving)
    {
        this.direction = direction;

        transform.position = waypoints[startIndex].position;
        targetIndex = startIndex + direction;
        target = waypoints[targetIndex];

        this.isMoving = isMoving;
    }

    private void FixedUpdate()
    {
        if (!isMoving) return;

        Move();
        Rotate();
    }

    private void Move()
    {
        float distance = Vector3.Distance(target.position, rb.position);
        if (distance <= distanceTreshold)
        {
            if (!TrySetNextTarget())
            {
                isMoving = false;
                OnWaypointsCompleted?.Invoke(this);
                return;
            }

            return;
        }

        Vector3 targetVector = Vector3.MoveTowards(rb.position, target.position, speed * Time.fixedDeltaTime);
        rb.MovePosition(targetVector);
    }

    private void Rotate()
    {
        if (!needRotation) return;

        Vector3 direction = target.position - rb.position;
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion lookAt = Quaternion.LookRotation(direction, Vector3.up);
        Quaternion targetLook = Quaternion.Slerp(rb.rotation, lookAt, Time.fixedDeltaTime * rotationSpeed);

        rb.MoveRotation(targetLook);
    }

    private bool TrySetNextTarget()
    {
        targetIndex += direction;

        if (direction == 1)
        {
            if (targetIndex >= waypoints.Count)
                return false;
        }

        else
        {
            if (targetIndex < 0)
                return false;
        }

        target = waypoints[targetIndex];
        return true;
    }
}