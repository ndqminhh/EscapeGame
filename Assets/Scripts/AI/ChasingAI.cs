using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ChasingAI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chaseSpeed = 4.2f;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        agent.speed = chaseSpeed;

        InvokeRepeating(nameof(UpdateDestination), 0f, 0.2f);
    }

    private void UpdateDestination()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        agent.SetDestination(player.position);
    }
}