using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class ChestWinController : MonoBehaviour
{
    [Header("Chest Settings")]
    public Animator chestAnimator;             
    public string openTriggerName = "Open";    

    [Header("UI")]
    public Text winText;                       
    public Text restartPromptText;             // Text to prompt restart

    [Header("Coin Settings")]
    public GameObject coinPrefab;              
    public int coinAmount = 20;                
    public float spawnRadius = 2f;             
    public float spawnHeight = 1f;             
    public float coinUpForce = 6f;             
    public float coinSpreadForce = 4f;         
    public bool unlimitedCoins = false;       
    public float spawnInterval = 0.3f;        

    private bool opened = false;

    void Start()
    {
        if (winText != null)
            winText.gameObject.SetActive(false);

        if (restartPromptText != null)
            restartPromptText.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !opened)
        {
            opened = true;

            if (chestAnimator != null)
                chestAnimator.SetTrigger(openTriggerName);

            if (winText != null)
            {
                winText.gameObject.SetActive(true);
                winText.text = "🎉 You Win!!! 🎉";
            }

            if (unlimitedCoins)
                InvokeRepeating(nameof(SpawnCoins), 0f, spawnInterval); 
            else
                SpawnCoins();

            Debug.Log("Treasure Chest opened - YOU WIN!");

            // Start the 5-second restart prompt
            StartCoroutine(RestartPromptCoroutine());
        }
    }

    void SpawnCoins()
    {
        if (coinPrefab == null) 
        {
            Debug.LogWarning("⚠️ No coinPrefab assigned in Inspector!");
            return;
        }

        for (int i = 0; i < coinAmount; i++)
        {
            Vector3 randomOffset = new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                spawnHeight,
                Random.Range(-spawnRadius, spawnRadius)
            );

            Vector3 spawnPos = transform.position + randomOffset;

            GameObject coin = Instantiate(coinPrefab, spawnPos, Random.rotation);

            Rigidbody rb = coin.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 randomDir = new Vector3(
                    Random.Range(-coinSpreadForce, coinSpreadForce),
                    Random.Range(coinUpForce * 0.5f, coinUpForce),
                    Random.Range(-coinSpreadForce, coinSpreadForce)
                );

                rb.AddForce(randomDir, ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
            }
        }
    }

    IEnumerator RestartPromptCoroutine()
    {
        // Wait 5 seconds before showing prompt
        yield return new WaitForSeconds(5f);

        if (restartPromptText != null)
        {
            restartPromptText.gameObject.SetActive(true);
            restartPromptText.text = "Press R to restart the game!";
        }

        // Wait for R key to reload scene
        while (true)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                break;
            }
            yield return null;
        }
    }
}
