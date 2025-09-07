using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("UI Elements")]
    public Text messageText;      // "YOU DIED" or "YOU WIN"
    public Text respawnText;      // "Press R to Restart" (death only)
    public Image fadePanel;       // Black overlay panel

    [Header("Fade Settings")]
    public float fadeDuration = 2f;
    public float messageDelay = 0.5f;
    public float respawnDelay = 2f;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        HideAllUI(true); // Reset instantly at start
    }

    // --------------------------
    // DEATH UI
    // --------------------------
    public void ShowDeathScreen()
    {
        StopAllCoroutines();
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        Debug.Log("Death sequence started");

        // Fade in but stop at 70% opacity so text is visible
        if (fadePanel) yield return StartCoroutine(FadeScreen(0.7f, fadeDuration));

        // Show "YOU DIED"
        yield return new WaitForSeconds(messageDelay);
        if (messageText)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "YOU DIED";
            messageText.transform.SetAsLastSibling();
        }

        // Show "Press R to Restart"
        yield return new WaitForSeconds(respawnDelay);
        if (respawnText)
        {
            respawnText.gameObject.SetActive(true);
            respawnText.text = "Press R to Restart";
            respawnText.transform.SetAsLastSibling();
        }
    }

    // --------------------------
    // WIN UI
    // --------------------------
    public void ShowWinScreen()
    {
        StopAllCoroutines();
        StartCoroutine(WinSequence());
    }

    private IEnumerator WinSequence()
    {
        // Fade in slightly for dramatic effect (optional)
        if (fadePanel) yield return StartCoroutine(FadeScreen(0.3f, fadeDuration));

        yield return new WaitForSeconds(messageDelay);

        if (messageText)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "YOU WIN!";
            messageText.transform.SetAsLastSibling();
        }

        // Don’t show respawn text, don’t pause game
        if (respawnText) respawnText.gameObject.SetActive(false);
    }

    // --------------------------
    // HELPERS
    // --------------------------
    public void HideAllUI(bool instant = false)
    {
        StopAllCoroutines();

        if (instant)
        {
            if (messageText) messageText.gameObject.SetActive(false);
            if (respawnText) respawnText.gameObject.SetActive(false);
            if (fadePanel) fadePanel.color = new Color(0, 0, 0, 0);
        }
        else
        {
            StartCoroutine(HideSequence());
        }
    }

    private IEnumerator HideSequence()
    {
        if (messageText) messageText.gameObject.SetActive(false);
        if (respawnText) respawnText.gameObject.SetActive(false);

        if (fadePanel) yield return StartCoroutine(FadeScreen(0f, fadeDuration));
    }

    private IEnumerator FadeScreen(float targetAlpha, float duration)
    {
        if (!fadePanel) yield break;

        float startAlpha = fadePanel.color.a;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float blend = Mathf.Clamp01(t / duration);
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, blend);
            fadePanel.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        fadePanel.color = new Color(0, 0, 0, targetAlpha);
    }
}
