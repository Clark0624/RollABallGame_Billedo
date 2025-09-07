using UnityEngine;

public class LavaGround : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object is the Player
        if (other.CompareTag("Player"))
        {
            // Check immunity timer before killing
            if (Time.time >= GameManager.Instance.CanDieAt)
            {
                GameManager.Instance.PlayerDied(other.gameObject);
                Debug.Log("🔥 Player touched lava and died!");
            }
            else
            {
                Debug.Log("🛡 Player is immune, survived the lava!");
            }
        }
    }
}
