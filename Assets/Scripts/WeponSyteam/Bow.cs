using UnityEngine;

public class Bow : Weapon
{
    [Header("Bow Settings")]
    public Projectile projectilePrefab;
    public Transform firePoint;

    private float currentScale = 1f;

    private PlayerController playerOwner;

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
        transform.localRotation = Quaternion.identity;
        gameObject.SetActive(true);

        UpdateRangeStats();
    }

    public override void Attack()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("[Bow] Projectile Prefab is missing!");
            return;
        }

        Vector3 spawnPos;
        Quaternion spawnRot;

        if (firePoint != null)
        {
            spawnPos = firePoint.position;
            spawnRot = firePoint.rotation;
        }
        else
        {
            spawnPos = transform.position;
            spawnRot = playerOwner != null ? playerOwner.transform.rotation : transform.rotation;
        }

        Projectile arrow = Instantiate(projectilePrefab, spawnPos, spawnRot);
        arrow.Setup(Damage, weaponElement);


        arrow.transform.localScale = arrow.transform.localScale * currentScale;

        Debug.Log($"[Bow] Fired Arrow Lv.{currentUpgradeLevel} (Size Multiplier: {currentScale}x)");
    }

    protected override void UpdateRangeStats()
    {
        currentScale = 1f + (rangePerUpgrade * currentUpgradeLevel);

        Debug.Log($"[Bow] Upgraded! Arrow Scale Multiplier is now: {currentScale}x");
    }
}