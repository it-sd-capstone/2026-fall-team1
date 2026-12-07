using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Transform startPosition;
    // add inventory when its ready
    // public Inventory playerInventory;

    private SaveData saveData;
    private const string SaveKey = "GameSave";

    private void Start()
    {
        // Automatically load saved checkpoint/position if a save exists for this scene
        if (HasSaveFile())
        {
            string json = PlayerPrefs.GetString(SaveKey);
            SaveData existingSave = JsonUtility.FromJson<SaveData>(json);
            if (existingSave != null && existingSave.currentScene == SceneManager.GetActiveScene().name)
            {
                LoadGame();
            }
        }
    }

    // Standard save using the player's current position
    public void SaveGame()
    {
        if (player == null) { Debug.LogError("Player reference is missing."); return; }
        SaveAtCheckpoint(player.transform.position, player.transform.rotation);
    }

    // Checkpoint save using the exact checkpoint spawn transform
    public void SaveAtCheckpoint(Vector3 checkpointPosition, Quaternion checkpointRotation)
    {
        if (SceneManager.GetActiveScene().name != "DesertTemple")
        {
            Debug.Log("Saving only available in Desert Temple.");
            return;
        }

        if (player == null) { Debug.LogError("Player reference is missing."); return; }

        saveData = new SaveData();

        saveData.health = Mathf.RoundToInt(player.CurrentHealth);
        saveData.lives = player.Lives;
        saveData.coins = player.Coins;

        saveData.currentScene = SceneManager.GetActiveScene().name;

        // Save the checkpoint's exact spawn position and rotation
        saveData.posX = checkpointPosition.x;
        saveData.posY = checkpointPosition.y;
        saveData.posZ = checkpointPosition.z;

        Vector3 rotation = checkpointRotation.eulerAngles;
        saveData.rotX = rotation.x;
        saveData.rotY = rotation.y;
        saveData.rotZ = rotation.z;

        // current inventory, add when ready
        // saveData.inventoryItems = playerInventory.GetItemList();

        string json = JsonUtility.ToJson(saveData);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log($"Checkpoint Saved at {checkpointPosition}");
    }

    public void LoadGame()
    {
        if (player == null) { Debug.LogError("Player reference is missing."); return; }

        if (!PlayerPrefs.HasKey(SaveKey)) { Debug.Log("No save file found."); return; }

        string json = PlayerPrefs.GetString(SaveKey);
        saveData = JsonUtility.FromJson<SaveData>(json);

        if (saveData == null) { Debug.LogError("Save data could not load."); return; }

        player.CurrentHealth = saveData.health;
        player.Lives = saveData.lives;
        player.Coins = saveData.coins;

        Vector3 position = new Vector3(saveData.posX, saveData.posY, saveData.posZ);

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null) { controller.enabled = false; }

        player.transform.position = position;
        player.transform.eulerAngles = new Vector3(saveData.rotX, saveData.rotY, saveData.rotZ);

        // apply inventory, add when ready
        // playerInventory.LoadItemList(saveData.inventoryItems);

        if (controller != null) { controller.enabled = true; }
        Debug.Log("Game Loaded");
    }

    public bool HasSaveFile() { return PlayerPrefs.HasKey(SaveKey); }

    public void DeleteSave()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
        else
        {
            Debug.Log("No save file(s) to delete.");
        }
    }

    public void NewGame()
    {
        if (player == null) { Debug.LogError("Player reference is missing."); return; }

        player.CurrentHealth = 100;
        player.Lives = 0;
        player.Coins = 0;
        // add when ready
        // playerInventory.ClearInventory();

        if (startPosition != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) { controller.enabled = false; }

            player.transform.SetPositionAndRotation(startPosition.position, startPosition.rotation);

            if (controller != null) { controller.enabled = true; }
        }
        Debug.Log("New game");
    }
}