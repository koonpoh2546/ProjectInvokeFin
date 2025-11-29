using UnityEngine;

public class Sword : Weapon
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackAngle = 90f;
    [SerializeField] private Vector3 attackOffset = new Vector3(0, 1.0f, 1.0f);

    public float AttackRange
    {
        get => attackRange;
        set => attackRange = value;
    }

    private PlayerController playerOwner;

    protected override void Awake()
    {
        base.Awake();

        baseRange = attackRange;
    }

    private void Start()
    {
        if (playerOwner == null && transform.parent != null)
        {
            playerOwner = transform.root.GetComponent<PlayerController>();
            if (playerOwner != null)
            {
                Debug.Log($"Sword: Auto-assigned playerOwner from parent");
            }
        }
    }

    protected override void Equip(PlayerController player)
    {
        playerOwner = player;
        transform.SetParent(player.rightHand);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(90, 0, 0);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Debug.Log($"Equipped Sword {GetUpgradeDisplay()}");
    }

    public void SetOwner(PlayerController player)
    {
        playerOwner = player;
    }

    protected override void UpdateRangeStats()
    {
        attackRange = baseRange + (rangePerUpgrade * currentUpgradeLevel);
        Debug.Log($"[Sword] Range updated to: {attackRange:F2}");
    }

    public override void Attack()
    {
        if (playerOwner == null)
        {
            Debug.LogWarning("Sword: No player owner!");
            return;
        }

        Vector3 attackPosition = playerOwner.rightHand.position
                               + playerOwner.transform.forward * attackOffset.z;

        Debug.Log($"[Sword {GetUpgradeDisplay()}] Attack Pos: {attackPosition} | Range: {attackRange:F2}");

        Collider[] hits = Physics.OverlapSphere(attackPosition, attackRange);

        int enemiesHit = 0;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy == null) continue;

                Vector3 dir = (hit.transform.position - attackPosition).normalized;
                float angle = Vector3.Angle(playerOwner.transform.forward, dir);

                if (angle < attackAngle / 2f)
                {
                    int finalDamage = CalculateDamage(enemy.element);

                    Debug.Log($"<color=cyan>[Sword Attack {GetUpgradeDisplay()}]</color> " +
                              $"Target:{hit.name} | Base:{Damage} | Final:{finalDamage} | " +
                              $"PlayerElement:{weaponElement} vs Enemy:{enemy.element}");

                    enemy.TakeDamage(finalDamage);
                    enemiesHit++;
                }
            }

            if (attackEffectPrefab != null)
            {
                
                Quaternion horizontalCorrection = Quaternion.Euler(90f, 180f, 0f);

                Quaternion finalRotation = playerOwner.transform.rotation * horizontalCorrection;

                GameObject effectInstance = Instantiate(
                    attackEffectPrefab,
                    playerOwner.rightHand.position,
                    finalRotation 
                );
                
                float scaleMultiplier = (baseRange > 0) ? (attackRange / baseRange) : 1f;

                effectInstance.transform.localScale = Vector3.one * scaleMultiplier;

                ParticleSystem ps = effectInstance.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    
                }
                else
                {
                    
                }
            }
        }

        if (enemiesHit == 0)
            Debug.Log("<color=yellow>[Sword] No enemies hit.</color>");
        else
            Debug.Log($"<color=lime>[Sword {GetUpgradeDisplay()}] Hit {enemiesHit} enemies!</color>");
    }

    private void OnDrawGizmosSelected()
    {
        if (playerOwner == null) return;

        Vector3 attackPosition = playerOwner.rightHand.position
                               + playerOwner.transform.forward * attackOffset.z;

        

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPosition, attackRange);

        Vector3 forward = playerOwner.transform.forward;
        Vector3 rightBound = Quaternion.Euler(0, attackAngle / 2f, 0) * forward;
        Vector3 leftBound = Quaternion.Euler(0, -attackAngle / 2f, 0) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(attackPosition, rightBound * attackRange);
        Gizmos.DrawRay(attackPosition, leftBound * attackRange);
    }
}