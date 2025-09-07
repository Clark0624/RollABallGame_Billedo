using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private int count;
    public float speed = 5f;
    public float jumpForce = 7f;
    private bool isGrounded;

    [Header("UI Settings")]
    public Text countText;
    public Text winText;
    public string label = "Collected Coins";

    [Header("Game Settings")]
    public int totalCoins = 10;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();

        if (winText != null)
        {
            winText.text = "";
        }
    }

    void Update()
    {
        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        // Movement input
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
        
        // ✅ Corrected: use rb.velocity instead of rb.linearVelocity
        Vector3 newVelocity = new Vector3(movement.x * speed, rb.linearVelocity.y, movement.z * speed);
        rb.linearVelocity = newVelocity;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pick Up"))
        {
            other.gameObject.SetActive(false);
            count++;
            Debug.Log("Coins collected: " + totalCoins);
            SetCountText();

            if (count >= totalCoins && winText != null)
            {
                winText.text = "🎉 YOU WIN! 🎉";
            }
        }
        else if (other.gameObject.CompareTag("Chest"))
        {
            if (winText != null)
            {
                winText.text = "🏆 YOU REACHED THE CHEST! 🏆";
            }
            Debug.Log("You Win!");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void SetCountText()
    {
        if (countText != null)
        {
            countText.text = label + ": " + count.ToString();
        }
    }
}
