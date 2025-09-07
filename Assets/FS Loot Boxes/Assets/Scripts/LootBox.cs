using UnityEngine;

public enum OpeningMethods
{
    OpenOnCollision,
    OpenOnKeyPress,
    OpenAlways
}

public class LootBox : MonoBehaviour
{
    [Header("Opening Options")]
    public OpeningMethods openingMethod = OpeningMethods.OpenOnKeyPress;
    public string playerTag = "Player";
    public KeyCode keyCode = KeyCode.E;

    [Header("Chest Options")]
    public bool bouncingBox = false;
    public bool closeOnExit = false;

    [Header("Contents")]
    public GameObject[] boxContents;

    [HideInInspector] public bool isOpen = false;

    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (openingMethod == OpeningMethods.OpenOnCollision && !isOpen)
            {
                Open();
            }
            else if (openingMethod == OpeningMethods.OpenOnKeyPress && Input.GetKeyDown(keyCode) && !isOpen)
            {
                Open();
            }
            else if (openingMethod == OpeningMethods.OpenAlways && !isOpen)
            {
                Open();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (closeOnExit && other.CompareTag(playerTag) && isOpen)
        {
            Close();
        }
    }

    public void Open()
    {
        if (animator != null)
        {
            animator.SetTrigger("openChest");
        }
        isOpen = true;
        Debug.Log("Chest Opened!");
        // TODO: Spawn loot here if needed
    }

    public void Close()
    {
        if (animator != null)
        {
            animator.SetTrigger("Close");
        }
        isOpen = false;
        Debug.Log("Chest Closed!");
    }

    public void BounceBox(bool bounce)
    {
        if (animator != null)
        {
            animator.SetBool("Bounce", bounce);
        }
    }
}