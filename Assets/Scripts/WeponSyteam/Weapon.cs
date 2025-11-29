using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public string WeaponID;
    public int Damage;

    [Tooltip("Time To attack")]
    public float attackRate = 0.5f;

    [HideInInspector] public float cooldownReadyTime = 0f;

    [Header("Elemental Settings")]
    public ElementType weaponElement = ElementType.Normal;

    [Header("Upgrade Settings")]
    public int currentUpgradeLevel = 0;
    public int maxUpgradeLevel = 5;

    [Header("Upgrade Stats Per Level")]
    public int damagePerUpgrade = 5;
    public float rangePerUpgrade = 0.2f;

    [Header("Weapon Effects")]
    public GameObject attackEffectPrefab;

    public float destroyEffectDelay = 2f;

    private Collider weaponCollider;

    protected int baseDamage;
    protected float baseRange;

    protected virtual void Awake()
    {
        weaponCollider = GetComponent<Collider>();

        if (weaponCollider != null)
            weaponCollider.isTrigger = true;

        baseDamage = Damage;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                OnCollect(player);
            }
        }
    }

    protected virtual void OnCollect(PlayerController player)
    {
        if (weaponCollider != null)
            weaponCollider.enabled = false;

        PlayerInventory.Instance.AddWeapon(this);

        Debug.Log($"Picked weapon: {WeaponID}");

        gameObject.SetActive(false);
    }

    public int CalculateDamage(ElementType target)
    {
        float multiplier = ElementalSystem.GetDamageMultiplier(weaponElement, target);
        return Mathf.RoundToInt(Damage * multiplier);
    }

    public virtual bool UpgradeWeapon()
    {
        if (currentUpgradeLevel >= maxUpgradeLevel)
        {
            Debug.Log($"<color=yellow>[{WeaponID}] Already at max upgrade level ({maxUpgradeLevel})!</color>");
            return false;
        }

        currentUpgradeLevel++;

        Damage = baseDamage + (damagePerUpgrade * currentUpgradeLevel);

        UpdateRangeStats();

        Debug.Log($"<color=lime>[{WeaponID}] Upgraded to Level {currentUpgradeLevel}!</color> " +
                  $"Damage: {Damage} (+{damagePerUpgrade}) | Range increased!");

        return true;
    }

    protected virtual void UpdateRangeStats()
    {
    }

    public string GetUpgradeDisplay()
    {
        return $"[Lv.{currentUpgradeLevel}/{maxUpgradeLevel}]";
    }

    public void CopyUpgradeStats(Weapon source)
    {
        currentUpgradeLevel = source.currentUpgradeLevel;
        Damage = source.Damage;
        baseDamage = source.baseDamage;
        attackRate = source.attackRate;

        cooldownReadyTime = source.cooldownReadyTime;

        UpdateRangeStats();
    }

    protected abstract void Equip(PlayerController player);
    public abstract void Attack();

    public virtual void AltAttack()
    {

    }
}