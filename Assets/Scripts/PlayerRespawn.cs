using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 spawnPoint;

    private void Start()
    {
        // Save where player started
        spawnPoint = transform.position;
    }

    public void Die()
    {
        Debug.Log("💀 Player died!");
        gameObject.SetActive(false); // Hide player instead of destroying
    }

    private void Update()
    {
        // Press R to respawn
        if (!gameObject.activeSelf && Input.GetKeyDown(KeyCode.R))
        {
            Respawn();
        }
    }

    private void Respawn()
    {
        Debug.Log("✅ Player respawned!");
        transform.position = spawnPoint;
        gameObject.SetActive(true);
    }
}
