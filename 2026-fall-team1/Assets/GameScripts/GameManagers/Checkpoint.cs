using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SaveManager saveManager;

    [Header("Spawn Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool deleteCheckpointAfterActivation = false;


    [SerializeField] private Transform spawnPoint;

    private bool isActivated = false;

    private void Awake()
    {
        // Automatically locate SaveManager in the scene if not assigned in Inspector
        if (saveManager == null)
        {
            saveManager = FindAnyObjectByType<SaveManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated && other.CompareTag(playerTag))
        {
            if (saveManager == null)
            {
                Debug.LogError("Checkpoint: SaveManager reference is missing!");
                return;
            }

            isActivated = true;

            Transform targetTransform = spawnPoint != null ? spawnPoint : transform;

            // Update the player's spawnPoint reference directly
            Player player = other.GetComponent<Player>();
            if (player != null && player.spawnPoint != null)
            {
                player.spawnPoint.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
                
            }

            saveManager.SaveAtCheckpoint(targetTransform.position, targetTransform.rotation);

            // Optionally destroy the checkpoint after activation, for use with one-time checkpoints
            if (deleteCheckpointAfterActivation)
            {
                Destroy(gameObject);
            }
        }
    }
}