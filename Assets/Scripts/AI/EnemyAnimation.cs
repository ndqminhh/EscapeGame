using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (animator == null || !agent.isOnNavMesh)
            return;

        float speed = agent.velocity.magnitude;

        animator.SetFloat("Speed", speed);
    }
}