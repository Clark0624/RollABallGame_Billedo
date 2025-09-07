using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Only die if immunity expired
            if (Time.time >= GameManager.Instance.CanDieAt)
                GameManager.Instance.PlayerDied(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            if (Time.time >= GameManager.Instance.CanDieAt)
                GameManager.Instance.PlayerDied(gameObject);
        }
    }
}
