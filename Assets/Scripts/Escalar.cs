using UnityEngine;

public class Escalar : MonoBehaviour
{
    private bool playerInZone = false;
    private bool isClimbing = false;
    private Rigidbody2D playerRb;

    public float climbSpeed = 4f;

    void Update()
    {
        if (playerInZone && Input.GetKeyDown(KeyCode.E))
        {
            isClimbing = !isClimbing;

            if (isClimbing)
            {
                playerRb.gravityScale = 0; // Quita gravedad
                playerRb.linearVelocity = Vector2.zero;
            }
            else
            {
                playerRb.gravityScale = 1; // Devuelve gravedad
            }
        }
    }

    void FixedUpdate()
    {
        if (isClimbing)
        {
            float vertical = Input.GetAxis("Vertical");
            playerRb.linearVelocity = new Vector2(0, vertical * climbSpeed);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            playerRb = other.GetComponent<Rigidbody2D>();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            isClimbing = false;
            playerRb.gravityScale = 1;
        }
    }
}