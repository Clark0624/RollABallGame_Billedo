using UnityEngine;

public class ChestOpenController : MonoBehaviour
{
    public Animator chestAnimator;   // Drag your chest Animator here in Inspector
    private bool isOpened = false;

    private void OnTriggerEnter(Collider other)
    {
        // If player collides and chest is not opened yet
        if (!isOpened && other.CompareTag("Player"))
        {
            chestAnimator.SetTrigger("Open");  // Play Open animation
            isOpened = true;                   // Prevents re-opening
        }
    }
}
