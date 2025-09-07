using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Motion")]
    public Vector3 moveOffset = new Vector3(0, -1.2f, 0);
    public float moveSpeed = 3f;
    public float waitTime = 1f;

    private Vector3 startPos, endPos;
    private float waitTimer;
    private bool goingDown;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + moveOffset;
    }

    void Update()
    {
        Vector3 target = goingDown ? endPos : startPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                goingDown = !goingDown;
                waitTimer = 0f;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.PlayerDied(other.gameObject);
    }
}
