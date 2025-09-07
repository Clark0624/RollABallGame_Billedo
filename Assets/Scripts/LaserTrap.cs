using UnityEngine;

public class LaserTrap : MonoBehaviour
{
    [Header("Laser Movement Settings")]
    public Vector3 moveOffset = new Vector3(0, 3f, 0);  // How far laser moves
    public float moveSpeed = 3f;                        // Speed of movement
    public float waitTime = 1f;                         // Wait time at each point

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool isAtStart = true;
    private float waitTimer;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + moveOffset;
    }

    void Update()
    {
        // Move towards target
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // If reached target, start wait timer
        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                // Switch between start and offset position
                isAtStart = !isAtStart;
                targetPos = isAtStart ? startPos : startPos + moveOffset;
                waitTimer = 0f;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("💀 Player hit by laser! Press R to respawn.");

            // Tell GameManager to handle death (like in SpikeTrap)
            GameManager.Instance.PlayerDied(other.gameObject);
        }
    }
}
