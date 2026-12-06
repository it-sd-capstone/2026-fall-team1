using UnityEngine;
using UnityEngine.UI;

public class ActiveInventoryHUD : MonoBehaviour
{
    public WeaponManager weaponManager;

    public Image[] weaponImages;
    public Image[] weaponHighlights;

    [System.Serializable]
    public class WeaponDisplaySettings
    {
        public string weaponName;
        public float displayScale = 1f;
        public Vector2 positionOffset = Vector2.zero;
    }

    public Vector2 baseImageSize = new Vector2(150f, 150f);
    public WeaponDisplaySettings[] weaponDisplaySettings;

    private void Start() { UpdateHUD(); }

    public void UpdateHUD()
    {
        if (weaponManager == null || weaponImages == null) return;

        for (int i = 0; i < weaponImages.Length; i++)
        {
            int weaponIndex = weaponManager.GetWeaponForSlot(i);

            bool available =
                weaponIndex >= 0 &&
                weaponManager.unlockedWeapons != null &&
                weaponManager.weaponImage != null &&
                weaponIndex < weaponManager.unlockedWeapons.Length &&
                weaponIndex < weaponManager.weaponImage.Length &&
                weaponManager.unlockedWeapons[weaponIndex] &&
                weaponManager.weaponImage[weaponIndex] != null;

            if (weaponImages[i] != null)
            {
                weaponImages[i].enabled = available;

                if (available)
                {
                    weaponImages[i].sprite = weaponManager.weaponImage[weaponIndex];
                    ApplyWeaponDisplaySettings(i, weaponIndex);
                }
            }

            if (weaponHighlights != null &&
                 i < weaponHighlights.Length &&
                 weaponHighlights[i] != null)
            {
                weaponHighlights[i].enabled = available &&
                    weaponManager.currentWeapon == weaponIndex;
            }
        }
    }

    private void ApplyWeaponDisplaySettings(int index, int weaponIndex)
    {
        float displayScale = 1f;
        Vector2 positionOffset = Vector2.zero;

        if (weaponDisplaySettings != null &&
            weaponIndex >= 0 &&
            weaponIndex < weaponDisplaySettings.Length &&
            weaponDisplaySettings[weaponIndex] != null)
        {
            displayScale = weaponDisplaySettings[weaponIndex].displayScale;
            positionOffset = weaponDisplaySettings[weaponIndex].positionOffset;
        }

        RectTransform weaponRect = weaponImages[index].rectTransform;
        weaponRect.sizeDelta = baseImageSize * displayScale;
        weaponRect.anchoredPosition = positionOffset;
        weaponRect.localScale = Vector3.one;
        weaponImages[index].preserveAspect = true;
    }

}

