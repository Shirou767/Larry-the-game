using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    [Header("Movement")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float stopDistance = 0.2f;
    public float waitTime = 2f;

    private int currentWaypointIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        MoveToWaypoint();
    }

    private void MoveToWaypoint()
    {
        Transform targetWaypoint = waypoints[currentWaypointIndex];

        Vector3 targetPosition = targetWaypoint.position;
        targetPosition.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, targetPosition);

        if (distance <= stopDistance)
        {
            WaitAtWaypoint();
            return;
        }

        Vector3 direction = (targetPosition - transform.position).normalized;

        transform.position += direction * moveSpeed * Time.deltaTime;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }

    private void WaitAtWaypoint()
    {
        if (!isWaiting)
        {
            isWaiting = true;
            waitTimer = waitTime;
        }

        waitTimer -= Time.deltaTime;

        if (waitTimer <= 0f)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }

            isWaiting = false;
        }
    }
}