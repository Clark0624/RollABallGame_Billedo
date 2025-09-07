using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Falling Settings")]
    public string playerTag = "Player";   // tag to detect
    public float fallDelay = 0.5f;        // time before the ground falls
    public float destroyDelay = 3f;       // time before platform is destroyed

    private Rigidbody rb;
    private bool triggered = false;

    void Start()
    {
        // Make sure the platform has a Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Start as kinematic so it doesn’t fall immediately
        rb.isKinematic = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!triggered && collision.gameObject.CompareTag(playerTag))
        {
            triggered = true;
            Invoke(nameof(Fall), fallDelay);
        }
    }

    private void Fall()
    {
        rb.isKinematic = false; // let gravity pull it down
        Destroy(gameObject, destroyDelay);
    }
}
