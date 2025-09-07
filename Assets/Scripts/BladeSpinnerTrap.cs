using UnityEngine;

public class BladeSpinnerTrap : MonoBehaviour
{
    [Header("Rotation Settings")]
    public Vector3 rotationAxis = Vector3.up; // Default: spin around Y axis
    public float rotationSpeed = 150f; // Degrees per second

    private void Update()
    {
        // Keep spinning the blade
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("☠ Player touched the spinning blade! Press R to respawn.");

            // ✅ Use GameManager death system instead of direct respawn call
            GameManager.Instance.PlayerDied(other.gameObject);
        }
    }
}
