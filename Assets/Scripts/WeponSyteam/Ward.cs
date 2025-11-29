using UnityEngine;

public class Wand : Weapon
{
    [Header("Magic Settings")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float castRange = 15f;

    [Header("Explosion Stats")]
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private float magicCooldown = 1.0f;

    private PlayerController playerOwner;

    protected override void Awake()
    {
        base.Awake();
        baseRange = castRange;

        attackRate = magicCooldown;
    }

    private void Start()
    {
        if (playerOwner == null)
            playerOwner = GetComponentInParent<PlayerController>();
    }

    protected override void Equip(PlayerController player)
    {
        playerOwner = player;
        transform.SetParent(player.rightHand);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        gameObject.SetActive(true);

        Debug.Log($"Equipped Wand: {WeaponID} (CD: {attackRate}s)");
    }

    public override void Attack()
    {
        if (playerOwner == null || explosionPrefab == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane playerPlane = new Plane(Vector3.up, playerOwner.transform.position);

        float distance;
        if (playerPlane.Raycast(ray, out distance))
        {
            Vector3 targetPoint = ray.GetPoint(distance);

            targetPoint.y = playerOwner.transform.position.y;

            float distToPlayer = Vector3.Distance(playerOwner.transform.position, targetPoint);

            if (distToPlayer > castRange)
            {
                Vector3 dir = (targetPoint - playerOwner.transform.position).normalized;
                targetPoint = playerOwner.transform.position + (dir * castRange);
            }

            CastExplosion(targetPoint);
        }
    }

    private void CastExplosion(Vector3 position)
    {
        GameObject boom = Instantiate(explosionPrefab, position, Quaternion.identity);

        Explosion expScript = boom.GetComponent<Explosion>();
        if (expScript != null)
        {
            expScript.Setup(Damage, explosionRadius, weaponElement);
        }
    }

    protected override void UpdateRangeStats()
    {
        explosionRadius += 0.5f;
        Debug.Log($"[Wand] Upgraded! Explosion Radius is now: {explosionRadius}");
    }

    public override void AltAttack()
    {
        if (playerOwner == null) return;
        CastExplosion(playerOwner.transform.position);
    }
}