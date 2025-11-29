using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 10f;
    public float lifeTime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                Debug.Log($"Projectile hit: {other.gameObject.name} (Tag: {other.tag})");
                player.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }

        Debug.Log($"<color=yellow>Check:</color> Hit Object: {other.gameObject.name} | Tag: {other.tag}");

        if (other.CompareTag("Enemy") || other.CompareTag("Projectile") || other.CompareTag("Grass"))
        {
            return;
        }

        Destroy(gameObject);
    }
}