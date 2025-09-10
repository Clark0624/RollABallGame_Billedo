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
    public Text categoryText;     // <-- NEW (for Easy, Medium, Hard display)

    [Header("Fade Settings")]
    public float fadeDuration = 2f;
    public float messageDelay = 0.5f;
    public float respawnDelay = 2f;

    private Coroutine categoryCoroutine; // track running coroutine

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        HideAllUI(true);

        if (categoryText) categoryText.gameObject.SetActive(false);

        // 🔹 Show category if chosen in MainMenu
        if (!string.IsNullOrEmpty(MainMenu.SelectedCategory))
        {
            Debug.Log("Showing category: " + MainMenu.SelectedCategory);
            ShowCategory(MainMenu.SelectedCategory);
        }
        else
        {
            Debug.LogWarning("⚠ No category set in MainMenu.SelectedCategory");
        }
    }

    // --------------------------
    // CATEGORY DISPLAY
    // --------------------------
    public void ShowCategory(string categoryName)
    {
        if (categoryCoroutine != null) StopCoroutine(categoryCoroutine);
        categoryCoroutine = StartCoroutine(CategorySequence(categoryName));
    }

    private IEnumerator CategorySequence(string categoryName)
    {
        if (categoryText == null) yield break;

        // Setup
        categoryText.text = categoryName;
        categoryText.color = new Color(categoryText.color.r, categoryText.color.g, categoryText.color.b, 1);
        categoryText.gameObject.SetActive(true);

        Debug.Log("✅ Category text showing: " + categoryName);

        // Wait 2 seconds visible
        yield return new WaitForSeconds(2f);

        // Fade out over 2 seconds
        float t = 0f;
        Color startColor = categoryText.color;
        while (t < 2f)
        {
            t += Time.deltaTime;
            float blend = Mathf.Clamp01(t / 2f);
            categoryText.color = new Color(startColor.r, startColor.g, startColor.b, 1 - blend);
            yield return null;
        }

        categoryText.gameObject.SetActive(false);
        categoryCoroutine = null;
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

        if (fadePanel) yield return StartCoroutine(FadeScreen(0.7f, fadeDuration));

        yield return new WaitForSeconds(messageDelay);
        if (messageText)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "YOU DIED";
            messageText.transform.SetAsLastSibling();
        }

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
        if (fadePanel) yield return StartCoroutine(FadeScreen(0.3f, fadeDuration));

        yield return new WaitForSeconds(messageDelay);

        if (messageText)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "YOU WIN!";
            messageText.transform.SetAsLastSibling();
        }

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
            if (categoryText) categoryText.gameObject.SetActive(false);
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
        if (categoryText) categoryText.gameObject.SetActive(false);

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
