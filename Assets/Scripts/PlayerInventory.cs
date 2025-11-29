using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance;

    private void Awake()
    {
        Instance = this;
    }

    public List<Weapon> weaponList = new List<Weapon>();

    public int currentWeaponIndex = -1;

    public int potionCount = 0;

    public delegate void InventoryChanged();
    public event InventoryChanged onChanged;

    public void AddWeapon(Weapon weaponPrefab)
    {
        Weapon existingWeapon = FindWeaponByID(weaponPrefab.WeaponID);

        if (existingWeapon != null)
        {
            bool upgraded = existingWeapon.UpgradeWeapon();

            if (upgraded)
            {
                Debug.Log($"<color=cyan>[Inventory]</color> Upgraded {existingWeapon.WeaponID} to Level {existingWeapon.currentUpgradeLevel}!");

                if (PlayerController.Instance != null && currentWeaponIndex != -1)
                {
                    int weaponIndex = weaponList.IndexOf(existingWeapon);
                    if (weaponIndex == currentWeaponIndex)
                    {
                        PlayerController.Instance.EquipWeaponAtIndex(currentWeaponIndex);
                    }
                }
            }
        }
        else
        {
            weaponList.Add(weaponPrefab);
            Debug.Log($"<color=green>[Inventory]</color> Added new weapon: {weaponPrefab.WeaponID}");

            if (currentWeaponIndex == -1)
                currentWeaponIndex = 0;
        }

        onChanged?.Invoke();
    }

    private Weapon FindWeaponByID(string weaponID)
    {
        foreach (Weapon weapon in weaponList)
        {
            if (weapon.WeaponID == weaponID)
                return weapon;
        }
        return null;
    }

    public void AddPotion(int amount)
    {
        potionCount += amount;
        onChanged?.Invoke();
    }

    public Weapon SwitchWeapon(int direction)
    {
        if (weaponList.Count == 0) return null;

        currentWeaponIndex += direction;

        if (currentWeaponIndex < 0)
            currentWeaponIndex = weaponList.Count - 1;
        if (currentWeaponIndex >= weaponList.Count)
            currentWeaponIndex = 0;

        onChanged?.Invoke();
        return weaponList[currentWeaponIndex];
    }

    public bool UsePotion()
    {
        if (potionCount > 0)
        {
            potionCount--;
            onChanged?.Invoke();
            return true;
        }
        return false;
    }

    public Weapon GetCurrentWeapon()
    {
        if (weaponList.Count == 0) return null;
        return weaponList[currentWeaponIndex];
    }


    public string GetWeaponInfo()
    {
        if (weaponList.Count == 0) return "No Weapons";

        Weapon current = GetCurrentWeapon();
        if (current == null) return "No Weapons";

        return $"{current.WeaponID} {current.GetUpgradeDisplay()} | DMG: {current.Damage}";
    }
}