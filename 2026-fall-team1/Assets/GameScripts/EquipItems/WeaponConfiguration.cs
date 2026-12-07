using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WeaponConfiguration : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject configurationPanel;
    public GameObject keybindingButton;

    public WeaponManager weaponManager;
    public ActiveInventoryHUD inventoryHUD;

    public Button[] slotButtons;
    public Image[] slotImages;

    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private int selectedSlot = -1;

    public void OpenConfiguration()
    {
        selectedSlot = -1;
        pauseMenu.SetActive(false);
        configurationPanel.SetActive(true);

        RefreshConfiguration();

        if (slotButtons.Length > 0) { SelectButton(slotButtons[0].gameObject); }
    }

    public void SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slotImages.Length) return;

        if (selectedSlot == -1)
        { selectedSlot = slotIndex; }
        else if (selectedSlot == slotIndex) { selectedSlot = -1; }
        else { weaponManager.SwapWeaponSlots(selectedSlot, slotIndex);
            selectedSlot = -1;
        }
        RefreshConfiguration();
    }

    public void ResetDefault()
    {
        weaponManager.ResetWeaponSlots();
        selectedSlot = -1;
        RefreshConfiguration();
    }

    public void BackToPause()
    {
        selectedSlot = -1;
        configurationPanel.SetActive(false);
        pauseMenu.SetActive(true);
        SelectButton(keybindingButton);
    }

    public void CloseConfiguration() 
    { 
        selectedSlot = -1;
        configurationPanel.SetActive(false);
    }

    public void RefreshConfiguration()
    {
        if (weaponManager == null) return;

        for (int i = 0; i < slotImages.Length; i++)
        {
            int weaponIndex = weaponManager.GetWeaponForSlot(i);

            if (slotImages[i] != null)
            {
                bool available =
                    weaponIndex >= 0 &&
                    weaponManager.weaponImage != null &&
                    weaponManager.unlockedWeapons != null &&
                    weaponIndex < weaponManager.weaponImage.Length &&
                    weaponIndex < weaponManager.unlockedWeapons.Length &&
                    weaponManager.unlockedWeapons[weaponIndex] &&
                    weaponManager.weaponImage[weaponIndex] != null;
                slotImages[i].enabled = available;

                if (available)
                {
                    slotImages[i].sprite = weaponManager.weaponImage[weaponIndex];
                    ApplyDisplaySettings(i,  weaponIndex);
                }
            }

            if (i < slotButtons.Length &&  slotButtons[i] != null)
            {
                ColorBlock colors = slotButtons[i].colors;

                colors.normalColor =
                    i == selectedSlot
                    ? selectedColor
                    : normalColor;
                colors.selectedColor =
                    i == selectedSlot
                    ? selectedColor
                    : colors.highlightedColor;

                slotButtons[i].colors = colors;
            }
        }
    }

    private void ApplyDisplaySettings(int slotIndex, int weaponIndex)
    {
        Vector2 baseSize = new Vector2(150f, 150f);
        float displayScale = 1f;
        Vector2 positionOffset = Vector2.zero;

        if (inventoryHUD != null)
        {
            baseSize = inventoryHUD.baseImageSize;

            if (inventoryHUD.weaponDisplaySettings != null &&
                weaponIndex >= 0 &&
                weaponIndex < inventoryHUD.weaponDisplaySettings.Length &&
                inventoryHUD.weaponDisplaySettings[weaponIndex] != null)
            {
                displayScale =
                    inventoryHUD.weaponDisplaySettings[weaponIndex].displayScale;
                positionOffset =
                    inventoryHUD.weaponDisplaySettings[weaponIndex].positionOffset;
            }
        }

        RectTransform weaponRect = slotImages[slotIndex].rectTransform;
        weaponRect.sizeDelta = baseSize * displayScale;
        weaponRect.anchoredPosition = positionOffset;
        weaponRect.localScale = Vector3.one;
        slotImages[slotIndex].preserveAspect = true;
    }

    private void SelectButton(GameObject button)
    {
        if (EventSystem.current != null && button != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(button);
        }
    }
}
