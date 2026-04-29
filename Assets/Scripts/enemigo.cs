using UnityEngine;

public class enemigo : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public Transform puntoA;
    public Transform puntoB;
    public float velocidad = 5f;

    [Header("Configuración de Combate")]
    public int daño = 10;

    private bool moviendoHaciaB = true;

    void Update()
    {
        if (puntoA == null || puntoB == null) return;

        Vector3 objetivo = moviendoHaciaB ? puntoB.position : puntoA.position;
        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, objetivo) < 0.1f)
        {
            moviendoHaciaB = !moviendoHaciaB;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Buscamos el script 'vida' en el objeto con el que chocamos
        if (collision.gameObject.CompareTag("Player"))
        {
            vida saludJugador = collision.gameObject.GetComponent<vida>();
            
            if (saludJugador != null)
            {
                saludJugador.tomar_daño(daño);
            }
        }
    }
}