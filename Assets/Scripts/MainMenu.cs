using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;  
    [SerializeField] private GameObject categoryPanel;   
    [SerializeField] private GameObject optionsPanel;   // 🔹 add this

    public void OpenCategories()
    {
        mainMenuPanel.SetActive(false);
        categoryPanel.SetActive(true);
    }

    public void PlayGame(string sceneName)
    {
        Debug.Log("Loading Scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

 public void OpenOptions()
{
    Debug.Log("Options menu opened! Hiding category, showing options.");
    mainMenuPanel.SetActive(false);

    if (categoryPanel != null) categoryPanel.SetActive(false);
    if (optionsPanel != null) optionsPanel.SetActive(true);
}

    public void CloseOptions()
    {
        Debug.Log("Closing Options menu...");
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);  // 🔹 go back to main menu
    }

    public void QuitGame()
    {
        Debug.Log("Quit Button Clicked!");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
