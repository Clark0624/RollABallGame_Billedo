using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;  
    [SerializeField] private GameObject categoryPanel;   
    [SerializeField] private GameObject optionsPanel;

    // 🔹 Store which category was chosen
    public static string SelectedCategory = "";

    public void OpenCategories()
    {
        mainMenuPanel.SetActive(false);
        categoryPanel.SetActive(true);
    }

    // -------------------------
    // CATEGORY BUTTONS
    // -------------------------
    public void SelectEasy()
    {
        SelectedCategory = "EASY MODE";   // <-- Save choice

        // Load Easy scene
        SceneManager.LoadScene("MiniGame1");
    }

    public void SelectMedium()
    {
        SelectedCategory = "MEDIUM MODE"; // <-- Save choice

        SceneManager.LoadScene("MiniGame2");
    }

    public void SelectHard()
    {
        SelectedCategory = "HARD MODE";   // <-- Save choice

        SceneManager.LoadScene("MiniGame3");
    }

    // -------------------------
    // OTHER MENUS
    // -------------------------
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
        mainMenuPanel.SetActive(true);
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
