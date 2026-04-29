using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public float speed = 5f;
    public float fuerzaSalto = 10f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool suelo;

    public Transform groundCheck;
    public float radio = 0.2f;
    public LayerMask capaPiso;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Movimiento horizontal
        moveInput = Input.GetAxis("Horizontal");

        // Detectar si está en el suelo
        suelo = Physics2D.OverlapCircle(groundCheck.position, radio, capaPiso);

        // Salto
        if (Input.GetButtonDown("Jump") && suelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }
    }

    void FixedUpdate()
    {
        // Movimiento horizontal sin afectar la gravedad
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }
}