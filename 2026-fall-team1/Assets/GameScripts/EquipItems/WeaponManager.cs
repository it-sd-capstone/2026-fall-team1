using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject[] weapons;
    public bool[] unlockedWeapons;
    public int currentWeapon = -1;

    [Header("Animation Settings")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private RuntimeAnimatorController defaultController;
    [Tooltip("Match the index order of the Weapons array. Leave empty for weapons using the default controller.")]
    [SerializeField] private AnimatorOverrideController[] weaponOverrideControllers;

    [Header("UI Settings")]
    public Sprite[] weaponImage;
    public ActiveInventoryHUD activeInventoryHUD;

    private void Start()
    {
        EquipWeapon(0);
        RefreshHUD();
    }

    public void EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length) { return; }
        if (weapons[index] == null) { return; }
        if (index >= unlockedWeapons.Length || !unlockedWeapons[index]) { return; }

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null) weapons[i].SetActive(false);
        }

        // Activate selected weapon
        weapons[index].SetActive(true);
        currentWeapon = index;

        // Swap the character's Animator Controller
        UpdateWeaponAnimator(index);

        RefreshHUD();
    }

    private void UpdateWeaponAnimator(int index)
    {
        if (characterAnimator == null) return;

        // Apply the override controller if one is assigned for this weapon index
        if (weaponOverrideControllers != null &&
            index < weaponOverrideControllers.Length &&
            weaponOverrideControllers[index] != null)
        {
            characterAnimator.runtimeAnimatorController = weaponOverrideControllers[index];
        }
        // Otherwise, fall back to the default controller
        else if (defaultController != null)
        {
            characterAnimator.runtimeAnimatorController = defaultController;
        }
    }

    public void UnequipAllWeapons()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null) weapons[i].SetActive(false);
        }

        currentWeapon = -1;

        if (characterAnimator != null && defaultController != null)
        {
            characterAnimator.runtimeAnimatorController = defaultController;
        }

        RefreshHUD();
    }

    public GameObject GetCurrentWeapon()
    {
        if (currentWeapon < 0 || currentWeapon >= weapons.Length)
            return null;

        return weapons[currentWeapon];
    }

    public void UnlockWeapon(int index)
    {
        if (index < 0 || index >= unlockedWeapons.Length) return;
        unlockedWeapons[index] = true;
    }

    public void RefreshHUD()
    {
        if (activeInventoryHUD != null) activeInventoryHUD.UpdateHUD();
    }
}