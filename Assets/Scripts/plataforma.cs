using UnityEngine;

public class plataforma : MonoBehaviour
{
    public Transform puntoA;
    public Transform puntoB;

    public float velocidad = 2f;
    public float tiempoEspera = 1f;

    private Rigidbody2D rb;
    private Transform objetivo;
    private float tiempoEsperaActual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        objetivo = puntoB;
    }

    void FixedUpdate()
    {
        if (tiempoEsperaActual > 0)
        {
            tiempoEsperaActual -= Time.fixedDeltaTime;
            return;
        }

        Vector2 nuevaPos = Vector2.MoveTowards(
            rb.position,
            objetivo.position,
            velocidad * Time.fixedDeltaTime
        );

        rb.MovePosition(nuevaPos);

        if (Vector2.Distance(rb.position, objetivo.position) < 0.05f)
        {
            objetivo = (objetivo == puntoA) ? puntoB : puntoA;
            tiempoEsperaActual = tiempoEspera;
        }
    }
}