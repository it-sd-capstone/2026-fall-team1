using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapon Settings")]
    public GameObject[] weapons;
    public bool[] unlockedWeapons;
    public int currentWeapon = -1;

    public bool unlockAllWeaponsOnStart = false;

    [Header("Animation Settings")]
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private RuntimeAnimatorController defaultController;
    [Tooltip("Match the index order of the Weapons array. Leave empty for weapons using the default controller.")]
    [SerializeField] private AnimatorOverrideController[] weaponOverrideControllers;

    [Header("UI Settings")]
    public Sprite[] weaponImage;
    public ActiveInventoryHUD activeInventoryHUD;

    private const int WeaponSlotCount = 4;
    private int[] slotToWeapon;


    private void Awake() { InitializeUnlockedWeapons(); InitializeWeaponSlots(); }

    private void Start()
    {
        EquipWeapon(0);
        RefreshHUD();
    }

    private void InitializeUnlockedWeapons()
    {
        if (weapons == null) return;

        if (unlockedWeapons == null || unlockedWeapons.Length != weapons.Length)
        {
            bool[] newUnlockedWeapons = new bool[weapons.Length];

            if (unlockedWeapons != null)
            {
                System.Array.Copy(
                    unlockedWeapons, newUnlockedWeapons,
                    Mathf.Min(unlockedWeapons.Length,
                        newUnlockedWeapons.Length));
            }
            unlockedWeapons = newUnlockedWeapons;
        }

        if (unlockAllWeaponsOnStart)
        {
            for (int i = 0; i < weapons.Length; i++)
            {
                unlockedWeapons[i] = weapons[i] != null;
            }
        }
    }

    private void InitializeWeaponSlots()
    {
        slotToWeapon = new int[WeaponSlotCount];
        for (int i = 0; i < slotToWeapon.Length; i++) { slotToWeapon[i] = i; }
    }

    public int GetWeaponForSlot(int slotIndex)
    {
        if (slotToWeapon == null || slotIndex < 0 || slotIndex >= slotToWeapon.Length)
        { return -1; }
        return slotToWeapon[slotIndex];
    }

    public void EquipSlot(int slotIndex)
    {
        int weaponIndex = GetWeaponForSlot(slotIndex);
        if (weaponIndex < 0) return;
        EquipWeapon(weaponIndex);
    }

    public void SwapWeaponSlots(int firstSlot, int secondSlot)
    {
        if (slotToWeapon == null) return;

        if (firstSlot < 0 || firstSlot >= slotToWeapon.Length ||
            secondSlot < 0 || secondSlot >= slotToWeapon.Length)
        { return; }

        if (firstSlot == secondSlot) return;

        int temporaryWeapon = slotToWeapon[firstSlot];
        slotToWeapon[firstSlot] = slotToWeapon[secondSlot];
        slotToWeapon[secondSlot] = temporaryWeapon;

        RefreshHUD();
    }

    public void ResetWeaponSlots()
    {
        InitializeWeaponSlots();
        RefreshHUD();
    }

    public void EquipWeapon(int index)
    {
        if (weapons == null) return;

        if (index < 0 || index >= weapons.Length) { return; }
        if (weapons[index] == null) { return; }
        if (unlockedWeapons == null ||
            index >= unlockedWeapons.Length ||
            !unlockedWeapons[index])
        { return; }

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
        { return null; }

        return weapons[currentWeapon];
    }

    public void UnlockWeapon(int index)
    {
        if (index < 0 || index >= unlockedWeapons.Length) { return; }
        unlockedWeapons[index] = true;
        RefreshHUD();
    }

    public void RefreshHUD()
    {
        if (activeInventoryHUD != null) activeInventoryHUD.UpdateHUD();
    }
}