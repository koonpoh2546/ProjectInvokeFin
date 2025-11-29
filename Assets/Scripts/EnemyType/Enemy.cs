using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [Tooltip("this elementtype")]
    public ElementType element = ElementType.Normal;

    public float maxHealth = 100f;
    public float damage = 10f;
    protected float currentHealth;

    protected enum State { Idle, Chase, Attack, Death }
    protected State currentState = State.Idle;

    protected PlayerController player;
    protected Animator animator;

    [Header("Normal Loot Settings")]
    public GameObject[] lootItems;
    [Range(0f, 1f)] public float lootChance = 0.5f;

    [Header("Rare/Extra Loot Settings")]
    public GameObject[] rareLootItems;
    [Range(0f, 1f)] public float rareLootChance = 0.1f;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    protected virtual void Start()
    {
        player = PlayerController.Instance;
        if (player == null) Debug.LogWarning($"{gameObject.name}: PlayerController not found!");
    }

    protected virtual void Update()
    {
        if (currentState == State.Death) return;
        if (player == null) return;
        UpdateBehavior();
    }

    protected abstract void UpdateBehavior();
    protected abstract void PerformAttack();

    public void TakeDamage(float damage)
    {
        if (currentState == State.Death) return;

        currentHealth -= damage;

        Debug.Log($"{gameObject.name} [elementtype {element}] Damge {damage}. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }

    }

    protected virtual void Die()
    {
        currentState = State.Death;

        if (lootItems.Length > 0 && Random.value <= lootChance)
        {
            int index = Random.Range(0, lootItems.Length);
            Instantiate(lootItems[index], transform.position + Vector3.up, Quaternion.identity);
            Debug.Log("Dropped Normal Loot");
        }

        if (rareLootItems.Length > 0 && Random.value <= rareLootChance)
        {
            int index = Random.Range(0, rareLootItems.Length);

            Vector3 dropPos = transform.position + Vector3.up + (Vector3.right * 0.5f);
            Instantiate(rareLootItems[index], dropPos, Quaternion.identity);
            Debug.Log("<color=yellow>Dropped Rare Loot!</color>");
        }

        Destroy(gameObject, 0.5f);
    }

    protected float GetDistanceToPlayer()
    {
        if (player == null) return float.MaxValue;
        return Vector3.Distance(transform.position, player.transform.position);
    }

    protected void LookAtPlayer()
    {
        if (player == null) return;
        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }
}