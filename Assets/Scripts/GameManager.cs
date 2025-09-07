using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Respawn Settings")]
    public float spawnImmunity = 10f; // seconds of invulnerability after respawn

    private GameObject player;
    private float canDieAt = 0f;       // next time player can die
    public float CanDieAt => canDieAt; // public read-only

    private bool isDead = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) Debug.LogError("Player not found! Make sure it has the 'Player' tag.");
        ResetImmunity(); // allow player to die immediately on start
    }

    private void ResetImmunity()
    {
        canDieAt = Time.time + spawnImmunity;
    }

    public void PlayerDied(GameObject playerObj)
    {
        // Check immunity
        if (Time.time < canDieAt) return;
        if (isDead) return;

        isDead = true;

        // Disable player
        if (playerObj != null)
            playerObj.SetActive(false);

        // Show death UI
        if (UIManager.Instance != null)
            UIManager.Instance.ShowDeathScreen();

        // Wait for restart input
        StartCoroutine(WaitForRestart());
    }

    private IEnumerator WaitForRestart()
    {
        while (true)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame(); // reload scene
                break;
            }
            yield return null;
        }
    }

    private void RestartGame()
    {
        // Reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Game restarted!");
    }
}
