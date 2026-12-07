using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private SaveManager saveManager;
    [SerializeField] private GameObject noSavePopup;
    [SerializeField] private GameObject popUpOkButton;
    [SerializeField] private GameObject loadGameButton;
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Hub"); 
    }

    public void LoadGame()
    {
        if (saveManager == null)
        { Debug.LogError("SaveManager reference is missing."); return; }

        if (saveManager.HasSaveFile())
        {
            SceneManager.LoadScene("DesertTemple");
        }
        else 
        { 
            noSavePopup.SetActive(true); 

            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(popUpOkButton);
        }
    }

    public void ClosePopup() 
    { 
        noSavePopup.SetActive(false); 

        EventSystem.current.SetSelectedGameObject(null) ;
        EventSystem.current.SetSelectedGameObject(loadGameButton);
    }
   

}
