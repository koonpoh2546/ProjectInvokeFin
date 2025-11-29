using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MeleeEnemy : Enemy
{
    [Header("Melee Settings")]
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float stoppingDistance = 1.5f;

    private NavMeshAgent agent;
    private float attackTimer = 0f;

    protected override void Awake()
    {
        base.Awake();
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogError($"{gameObject.name}: NavMeshAgent component is missing!");
            return;
        }

        agent.speed = chaseSpeed;
        agent.stoppingDistance = stoppingDistance;
    }

    protected override void UpdateBehavior()
    {
        if (player == null || agent == null) return;

        float distance = GetDistanceToPlayer();
        attackTimer -= Time.deltaTime;

        if (distance <= attackDistance)
        {
            currentState = State.Attack;
            agent.isStopped = true;

            LookAtPlayer();
            PerformAttack();

            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", true);
            }
        }
        else
        {
            currentState = State.Chase;
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);

            if (animator != null)
            {
                animator.SetBool("IsWalking", true);
                animator.SetBool("IsAttacking", false);
            }
        }
    }

    protected override void PerformAttack()
    {
        if (attackTimer <= 0 && player != null)
        {
            player.TakeDamage(damage);

            if (animator != null)
                animator.SetTrigger("Attack");

            Debug.Log($"{gameObject.name} melee attacks for {damage} damage!");
            attackTimer = attackCooldown;
        }
    }

    protected override void Die()
    {
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        base.Die();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);
    }
}