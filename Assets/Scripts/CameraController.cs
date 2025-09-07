using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    void Start()
    {
        if (player != null)
            offset = transform.position - player.transform.position;
    }

    void Update()
    {
        if (player == null) return; // ✅ avoid MissingReferenceException

        transform.position = player.transform.position + offset;
    }

    // ✅ Call this when player respawns to reassign the reference
    public void SetPlayer(GameObject newPlayer)
    {
        player = newPlayer;
        if (player != null)
            offset = transform.position - player.transform.position;
    }
}
