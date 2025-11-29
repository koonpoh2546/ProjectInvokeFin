using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 20f;
    public float lifetime = 3f;

    private int damage;
    private ElementType element;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    public void Setup(int weaponDamage, ElementType weaponElement)
    {
        this.damage = weaponDamage;
        this.element = weaponElement;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) return;

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            float multiplier = ElementalSystem.GetDamageMultiplier(element, enemy.element);
            int finalDamage = Mathf.RoundToInt(damage * multiplier);

            Debug.Log($"[Arrow Hit] Base: {damage} | Final: {finalDamage} (Element x{multiplier})");

            enemy.TakeDamage(finalDamage);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}





