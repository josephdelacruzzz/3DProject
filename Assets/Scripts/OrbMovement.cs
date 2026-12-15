using UnityEngine;
using UnityEngine.AI;

// Moves an orb between patrol points
public class OrbMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.25f;
    [SerializeField] private float waitAtPoint = 2f;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private bool chooseRandomPoint = true;

    private NavMeshAgent agent;
    private int currentPoint = -1;
    private float waitTimer;

    // Cache the navigation agent
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Set up the agent and pick the first point
    private void Start()
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                $"{name} is not standing on the NavMesh."
            );
            return;
        }

        agent.speed = moveSpeed;
        agent.stoppingDistance = 0.15f;
        agent.updateRotation = false;

        MoveToNextPoint();
    }

    // Wait at each point, then move on
    private void Update()
    {
        if (!agent.isOnNavMesh ||
            patrolPoints == null ||
            patrolPoints.Length == 0 ||
            agent.pathPending)
        {
            return;
        }

        if (agent.remainingDistance >
            agent.stoppingDistance)
        {
            waitTimer = 0f;
            return;
        }

        waitTimer += Time.deltaTime;

        if (waitTimer >= waitAtPoint)
        {
            waitTimer = 0f;
            MoveToNextPoint();
        }
    }

    // Choose the next point, randomly or in order
    private void MoveToNextPoint()
    {
        if (patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            return;
        }

        int nextPoint;

        if (chooseRandomPoint)
        {
            if (patrolPoints.Length == 1)
            {
                nextPoint = 0;
            }
            else
            {
                do
                {
                    nextPoint =
                        Random.Range(
                            0,
                            patrolPoints.Length
                        );
                }
                while (nextPoint == currentPoint);
            }
        }
        else
        {
            nextPoint =
                (currentPoint + 1) %
                patrolPoints.Length;
        }

        if (patrolPoints[nextPoint] == null)
        {
            Debug.LogWarning(
                $"{name} has an empty patrol point."
            );
            return;
        }

        if (NavMesh.SamplePosition(
            patrolPoints[nextPoint].position,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            currentPoint = nextPoint;
            agent.isStopped = false;
            agent.SetDestination(hit.position);
        }
        else
        {
            Debug.LogWarning(
                $"Patrol point {patrolPoints[nextPoint].name} " +
                $"is not near the NavMesh."
            );
        }
    }

    // Show the patrol points in the editor
    private void OnDrawGizmosSelected()
    {
        if (patrolPoints == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null)
            {
                continue;
            }

            Gizmos.DrawWireSphere(
                patrolPoints[i].position,
                0.2f
            );

            if (i + 1 < patrolPoints.Length &&
                patrolPoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    patrolPoints[i].position,
                    patrolPoints[i + 1].position
                );
            }
        }
    }
}