using UnityEngine;
using UnityEngine.SceneManagement;


public class PortalTransport : MonoBehaviour
{
    [Header("Destination")]
    [Tooltip("Exact name of the scene to load (must be added to Build Settings)")]
    public string targetSceneName;

    [Header("Player Detection")]
    public string playerTag = "Player";

    //SaveManager saveManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (!string.IsNullOrEmpty(targetSceneName))
            {
                //Save the game before teleporting to the next scene, I dont know how the SaveManager is set up
                //so I commented it out for now, but you can uncomment it out once it's functioning!!!!!!!!!!!!!!!!

                //saveManager.SaveGame();
                SceneManager.LoadScene(targetSceneName);
            }
            else
            {
                Debug.LogWarning("ScenePortal: Target scene name is empty!");
            }
        }
    }
}
