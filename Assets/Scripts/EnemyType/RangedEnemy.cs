using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RangedEnemy : Enemy
{
    [Header("Ranged Settings")]
    public EnemyProjectile projectilePrefab;
    public Transform firePoint;

    public float attackRange = 10f;
    public float keepDistance = 8f;
    public float attackCooldown = 2f;

    private NavMeshAgent agent;
    private float attackTimer = 0f;

    protected override void Awake()
    {
        base.Awake();
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = keepDistance;
    }

    protected override void UpdateBehavior()
    {
        if (player == null) return;

        float distance = GetDistanceToPlayer();
        attackTimer -= Time.deltaTime;

        LookAtPlayer();

        if (distance <= attackRange)
        {
            //agent.isStopped = true;
            currentState = State.Attack;

            if (animator != null)
            {
                animator.SetBool("IsWalking", false);
                animator.SetBool("IsAttacking", true);
            }

            PerformAttack();
        }
        else
        {
          
            currentState = State.Chase;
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
        if (attackTimer <= 0 && projectilePrefab != null)
        {
            if (animator != null) animator.SetTrigger("Attack");

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up;
            EnemyProjectile bullet = Instantiate(projectilePrefab, spawnPos, transform.rotation);
            bullet.damage = damage;

            Debug.Log($"{gameObject.name} fired a shot!");
            attackTimer = attackCooldown;
        }
    }
}