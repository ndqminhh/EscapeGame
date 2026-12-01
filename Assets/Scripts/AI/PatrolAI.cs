using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PatrolAI : MonoBehaviour
{
    public enum AIState
    {
        Patrolling,
        Chasing,
        Investigating
    }

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private HologramDecoy hologramDecoy;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField] private float loseRadius = 10f;
    [SerializeField] private float hologramRadius = 9f;

    [Header("Movement Settings")]
    [SerializeField] private float patrolSpeed = 2.5f;
    [SerializeField] private float chaseSpeed = 3.8f;
    [SerializeField] private float investigateSpeed = 3f;

    [Header("Current State")]
    [SerializeField] private AIState currentState;

    private NavMeshAgent agent;
    private int patrolIndex;
    private float nextChaseUpdate;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        currentState = AIState.Patrolling;

        if (agent.isOnNavMesh)
            MoveToPatrolPoint();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || player == null || !agent.isOnNavMesh)
        {
            return;
        }

        float playerDistance = Vector3.Distance(transform.position, player.position);

        if (ShouldInvestigateHologram())
        {
            if (currentState != AIState.Investigating)
            {
                currentState = AIState.Investigating;

                agent.speed = investigateSpeed;

                agent.SetDestination(hologramDecoy.DecoyPosition);
            }

            return;
        }

        switch (currentState)
        {
            case AIState.Patrolling:
                HandlePatrolling(playerDistance);
                break;

            case AIState.Chasing:
                HandleChasing(playerDistance);
                break;

            case AIState.Investigating:
                FinishInvestigation(playerDistance);
                break;
        }
    }

    private bool ShouldInvestigateHologram()
    {
        if (hologramDecoy == null || !hologramDecoy.IsActive)
        {
            return false;
        }

        float distance = Vector3.Distance(transform.position, hologramDecoy.DecoyPosition);

        return distance <= hologramRadius || currentState == AIState.Investigating;
    }

    private void HandlePatrolling(float playerDistance)
    {
        if (playerDistance <= detectionRadius)
        {
            StartChasing();
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= 0.3f)
        {
            NextPatrolPoint();
        }
    }

    private void HandleChasing(float playerDistance)
    {
        if (playerDistance > loseRadius)
        {
            StartPatrolling();
            return;
        }

        if (Time.time >= nextChaseUpdate)
        {
            agent.SetDestination(player.position);

            nextChaseUpdate = Time.time + 0.2f;
        }
    }

    private void FinishInvestigation(float playerDistance)
    {
        if (playerDistance <= detectionRadius)
        {
            StartChasing();
        }
        else
        {
            StartPatrolling();
        }
    }

    private void StartChasing()
    {
        currentState = AIState.Chasing;

        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        nextChaseUpdate = Time.time + 0.2f;
    }

    private void StartPatrolling()
    {
        currentState = AIState.Patrolling;

        MoveToPatrolPoint();
    }

    private void NextPatrolPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;

        MoveToPatrolPoint();
    }

    private void MoveToPatrolPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        agent.speed = patrolSpeed;

        agent.SetDestination(patrolPoints[patrolIndex].position);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, loseRadius);

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(transform.position, hologramRadius);
    }
}