using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;   // drag MainMenuPanel here
    [SerializeField] private GameObject categoryPanel;   // drag CategoryPanel here

    // Called when Start is clicked
    public void OpenCategories()
    {
        Debug.Log("Start Button Clicked!");
        mainMenuPanel.SetActive(false);   // hide menu
        categoryPanel.SetActive(true);    // show category choices
    }

    // Called when Level 1/2/3 is clicked
    public void PlayGame(string sceneName)
    {
        Debug.Log("Loading Scene: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void OpenOptions()
    {
        Debug.Log("Options menu opened!");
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
