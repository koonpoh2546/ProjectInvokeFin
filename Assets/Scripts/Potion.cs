using UnityEngine;

public class Potion : MonoBehaviour
{
    [Header("Settings")]
    public int amount = 1;

    [Header("Visuals (Optional)")]
    public float rotateSpeed = 50f;
    public float floatSpeed = 0.5f;
    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        float newY = startPos.y + Mathf.Sin(Time.time * 2f) * floatSpeed;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddPotion(amount);
                Debug.Log($"<color=green>Picked up {amount} potion(s)! Total: {PlayerInventory.Instance.potionCount}</color>");

                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("PlayerInventory Instance not found!");
            }
        }
    }
}