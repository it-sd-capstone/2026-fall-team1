using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private GameObject firstButton;
    [SerializeField] private GameObject secondButton;
    [SerializeField] private GameObject thirdButton;
    [SerializeField] private GameObject fourthButton;
    [SerializeField] private GameObject fifthButton;

    private bool isPaused;

    private void Start()
    {
        pauseScreen.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void TogglePause() { if (isPaused) Resume(); else Pause(); }

    public void Pause()
    {
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        if (EventSystem.current != null && firstButton != null) {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
        if (EventSystem.current != null && secondButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(secondButton);
        }
        if (EventSystem.current != null && thirdButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(thirdButton);
        }
        if (EventSystem.current != null && fourthButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(fourthButton);
        }
        if (EventSystem.current != null && fifthButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(fifthButton);
        }

    }

    public void Resume()
    {
        if (!isPaused) return;
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

    }

    public void SaveGame() { if (saveManager != null) saveManager.SaveGame(); }
    public void LoadGame() { if (saveManager != null) saveManager.LoadGame(); }

}
