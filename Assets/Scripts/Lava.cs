using UnityEngine;

public class Lava : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Call the GameManager to handle player death
            GameManager.Instance.PlayerDied(other.gameObject);

            Debug.Log("🔥 Player fell into lava and died!");
        }
    }
}
