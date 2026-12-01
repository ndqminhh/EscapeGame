using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class WanderingAI : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 14f;
    [SerializeField] private float wanderSpeed = 2.5f;
    [SerializeField] private float waitTime = 1.5f;

    private NavMeshAgent agent;
    private float nextDecisionTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        agent.speed = wanderSpeed;
    }

    private void Update()
    {
        if (!agent.isOnNavMesh || agent.pathPending)
            return;

        bool arrived = !agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.2f;

        if (arrived && Time.time >= nextDecisionTime)
        {
            ChooseRandomDestination();
            nextDecisionTime = Time.time + waitTime;
        }
    }

    private void ChooseRandomDestination()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 randomPoint = Random.insideUnitCircle * wanderRadius;

            Vector3 destination = transform.position + new Vector3(randomPoint.x, 0f, randomPoint.y);

            if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 2f, agent.areaMask))
            {
                NavMeshPath path = new NavMeshPath();

                if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete)
                {
                    agent.SetPath(path);
                    return;
                }
            }
        }
    }
}