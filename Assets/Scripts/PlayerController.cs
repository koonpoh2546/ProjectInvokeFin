using UnityEngine;
using System;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 720f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    public float CurrentHealth => currentHealth;

    public event Action onHealthChanged;

    [Header("Combat Settings")]
    private Weapon currentSourceWeapon;

    [Header("Potion Settings")]
    public float potionHealAmount = 20f;

    [Header("References")]
    public Transform cameraTransform;
    public Transform rightHand;

    private CharacterController controller;
    private Vector3 velocity;
    private Weapon equippedWeapon;

    public static PlayerController Instance { get; private set; }

    public Animator animator;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        if (cameraTransform == null)
        {
            Camera cam = Camera.main;
            if (cam != null) cameraTransform = cam.transform;
        }

        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (currentHealth <= 0) return;

        HandleMovement();
        HandleAttack();
        HandleWeaponScroll();
        HandlePotionUse();
    }

    private void HandleWeaponScroll()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            int dir = scroll > 0 ? -1 : 1;

            Weapon prefab = PlayerInventory.Instance.SwitchWeapon(dir);
            if (prefab == null) return;

            EquipWeapon(prefab);
        }
    }

    public void EquipWeaponAtIndex(int index)
    {
        if (PlayerInventory.Instance.weaponList.Count == 0) return;
        if (index < 0 || index >= PlayerInventory.Instance.weaponList.Count) return;

        Weapon prefab = PlayerInventory.Instance.weaponList[index];
        PlayerInventory.Instance.currentWeaponIndex = index;
        EquipWeapon(prefab);
    }

    private void EquipWeapon(Weapon prefab)
    {
        currentSourceWeapon = prefab;

        if (equippedWeapon != null)
            Destroy(equippedWeapon.gameObject);

        Weapon newWeapon = Instantiate(prefab, rightHand);
        newWeapon.gameObject.SetActive(true);
        newWeapon.transform.localPosition = Vector3.zero;
        newWeapon.transform.localRotation = Quaternion.identity;

        newWeapon.CopyUpgradeStats(prefab);

        Collider col = newWeapon.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        equippedWeapon = newWeapon;

        Sword sword = newWeapon as Sword;
        if (sword != null)
        {
            sword.SetOwner(this);
            Debug.Log($" Equipped: {newWeapon.WeaponID} {newWeapon.GetUpgradeDisplay()} | " +
                     $"Damage: {newWeapon.Damage} | Rate: {newWeapon.attackRate} | Element: {newWeapon.weaponElement} | Owner set!");
        }
        else
        {
            Debug.Log($" Equipped: {newWeapon.WeaponID} {newWeapon.GetUpgradeDisplay()} | " +
                     $"Damage: {newWeapon.Damage} | Rate: {newWeapon.attackRate} | Element: {newWeapon.weaponElement}");
        }
    }

    private void HandlePotionUse()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (PlayerInventory.Instance.UsePotion())
            {
                Heal(potionHealAmount);
                Debug.Log($"Used potion! Healed {potionHealAmount} HP.");
            }
            else
            {
                Debug.Log("No potion left!");
            }
        }
    }

    private void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = (Vector3.right * h + Vector3.forward * v).normalized;

        if (move.magnitude >= 0.1f)
            controller.Move(move * moveSpeed * Time.deltaTime);

        RotateTowardsMouse();

        // --- ส่วนที่แก้ไขสำหรับการกระโดด ---

        // 1. รีเซ็ตแรงโน้มถ่วงเมื่ออยู่บนพื้น
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // ค่าลบนิดหน่อยเพื่อให้ตัวละครเกาะพื้นแน่น
        }

        // 2. เช็คการกระโดด (ต้องอยู่บนพื้น และกดปุ่ม Jump)
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            // สูตรคำนวณความเร็วแนวแกน Y เพื่อให้กระโดดได้ความสูงตาม jumpHeight
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // 3. ใส่แรงโน้มถ่วงและเคลื่อนที่
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

    }

    private void RotateTowardsMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane ground = new Plane(Vector3.up, transform.position);

        if (ground.Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);
            Vector3 dir = point - transform.position;
            dir.y = 0;

            if (dir.magnitude > 0.1f)
            {
                Quaternion rot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, rotationSpeed * Time.deltaTime);
            }
        }
    }

    private void HandleAttack()
    {
        if (equippedWeapon == null || currentSourceWeapon == null) return;
        if (Time.time < currentSourceWeapon.cooldownReadyTime) return;

        if (Input.GetButtonDown("Fire1"))
        {
            equippedWeapon.Attack();

            currentSourceWeapon.cooldownReadyTime = Time.time + equippedWeapon.attackRate;
        }
        else if (Input.GetButtonDown("Fire2"))
        {
            equippedWeapon.AltAttack();
            currentSourceWeapon.cooldownReadyTime = Time.time + equippedWeapon.attackRate;
        }
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        onHealthChanged?.Invoke();
    }

    public void SetWeapon(Weapon weapon)
    {
        equippedWeapon = weapon;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        onHealthChanged?.Invoke();

        Debug.Log($"Player took {damage} damage! HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player Died!");

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowLoseScreen();
        }
    }
}