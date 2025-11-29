using UnityEngine;
using System.Collections.Generic;

public class Spear : Weapon
{
    [Header("Spear Melee Settings")]
    [SerializeField] private float stabRange = 4f;
    [SerializeField] private float stabRadius = 0.5f;

    [Header("Spear Ranged Settings")]
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;

    private PlayerController playerOwner;

    protected override void Awake()
    {
        base.Awake();
        baseRange = stabRange;
    }

    private void Start()
    {
        if (playerOwner == null)
        {
            playerOwner = GetComponentInParent<PlayerController>();
            if (playerOwner == null && transform.root != null)
            {
                playerOwner = transform.root.GetComponent<PlayerController>();
            }
        }

        UpdateRangeStats();
    }

    protected override void Equip(PlayerController player)
    {
        playerOwner = player;
        transform.SetParent(player.rightHand);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(90, 0, 0);

        gameObject.SetActive(true);
        UpdateRangeStats();
    }

    public override void Attack()
    {
        if (playerOwner == null) return;

        PerformMeleeStab();
    }

    public override void AltAttack()
    {
        if (playerOwner == null) return;
        PerformRangedShot();
    }

    private void PerformMeleeStab()
    {
        float attackHeight = (firePoint != null) ? firePoint.position.y : playerOwner.transform.position.y + 1.0f;

        Vector3 origin = playerOwner.transform.position;
        origin.y = attackHeight;

        origin -= playerOwner.transform.forward * 0.2f;

        Vector3 direction = playerOwner.transform.forward;
        float actualRange = stabRange + 0.2f; 

        Debug.DrawRay(origin, direction * actualRange, Color.red, 1.0f);

        RaycastHit[] hits = Physics.SphereCastAll(origin, stabRadius, direction, actualRange, Physics.DefaultRaycastLayers);

        Debug.Log($"[Spear] Cast at Height: {origin.y} | Found: {hits.Length} objects");

        HashSet<GameObject> hitVictims = new HashSet<GameObject>();
        bool hitSomething = false;

        foreach (RaycastHit hit in hits)
        {

            if (hit.collider.gameObject == playerOwner.gameObject) continue;
            if (hitVictims.Contains(hit.collider.gameObject)) continue;

            if (hit.collider.CompareTag("Enemy"))
            {
                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();

                if (enemy != null)
                {
                    int meleeDamage = CalculateDamage(enemy.element);
                    enemy.TakeDamage(meleeDamage);

                    hitVictims.Add(hit.collider.gameObject);
                    hitSomething = true;

                    Debug.Log($"<color=green>[Spear] HIT TARGET! -> {enemy.name} for {meleeDamage} dmg</color>");
                }
                else
                {
                    Debug.LogWarning($"<color=yellow>[Spear] Tag Enemy found but Script Enemy missing on {hit.collider.name}</color>");
                }
            }
        }

        if (!hitSomething && hits.Length > 0)
        {
            Debug.Log("<color=yellow>[Spear] Hit something but not Enemy</color>");
        }
    }

    private void PerformRangedShot()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("[Spear] Projectile Prefab is missing!");
            return;
        }

        Vector3 spawnPos = firePoint != null ? firePoint.position : playerOwner.transform.position + Vector3.up;
        Quaternion spawnRot = playerOwner.transform.rotation;

        Projectile magicSpear = Instantiate(projectilePrefab, spawnPos, spawnRot);
        magicSpear.Setup(Damage, weaponElement);
    }

    protected override void UpdateRangeStats()
    {
        stabRange = baseRange + (rangePerUpgrade * currentUpgradeLevel);
    }

    private void OnDrawGizmosSelected()
    {
        if (playerOwner != null)
        {
            float attackHeight = (firePoint != null) ? firePoint.position.y : playerOwner.transform.position.y + 1.0f;

            Vector3 origin = playerOwner.transform.position;
            origin.y = attackHeight;
            origin -= playerOwner.transform.forward * 0.2f;

            Vector3 direction = playerOwner.transform.forward;
            Vector3 target = origin + (direction * (stabRange + 0.2f));

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origin, stabRadius);
            Gizmos.DrawWireSphere(target, stabRadius);

            Vector3 right = Vector3.Cross(direction, Vector3.up).normalized * stabRadius;
            Vector3 up = Vector3.Cross(direction, right).normalized * stabRadius;

            Gizmos.color = new Color(0, 1, 1, 0.5f);
            Gizmos.DrawLine(origin + up, target + up);
            Gizmos.DrawLine(origin - up, target - up);
            Gizmos.DrawLine(origin + right, target + right);
            Gizmos.DrawLine(origin - right, target - right);

            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin, target);
        }
    }
}