using UnityEngine;

public class Explosion : MonoBehaviour
{
    [Header("Visual Settings")]
    public float lifeTime = 1.0f;

    private int damage;
    private float radius;
    private ElementType element;

    private void Start()
    {
        Destroy(gameObject, lifeTime);

        Explode();
    }

    public void Setup(int dmg, float rad, ElementType elem)
    {
        this.damage = dmg;
        this.radius = rad;
        this.element = elem;
    }

    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        int hitCount = 0;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    float multiplier = ElementalSystem.GetDamageMultiplier(element, enemy.element);
                    int finalDamage = Mathf.RoundToInt(damage * multiplier);

                    enemy.TakeDamage(finalDamage);
                    hitCount++;

                    Debug.Log($"[Explosion] Hit {enemy.name} | Dmg: {finalDamage}");
                }
            }
        }

        if (hitCount > 0)
            Debug.Log($"<color=red>BOOM! Hit {hitCount} enemies.</color>");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, radius);
    }
}
