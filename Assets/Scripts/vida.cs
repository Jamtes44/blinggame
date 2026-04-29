using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class vida : MonoBehaviour
{
    public float salud_maxima = 100f;
    private float salud_actual;

    void Start()
    {
        salud_actual = salud_maxima;
    }

    public void tomar_daño(float daño)
    {
        salud_actual -= daño;
        if (salud_actual <= 0)
        {
            morir();
        }
    }

    void morir()
    {
        // Buscamos el Canvas que tiene el script gestor_escena
        gestor_escena gestor = Object.FindFirstObjectByType<gestor_escena>();
        
        if (gestor != null)
        {
            gestor.mostrar_mensaje_muerte();
        }

        GetComponent<Movimiento>().enabled = false;
        StartCoroutine(regresar_al_menu());
    }

    IEnumerator regresar_al_menu()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(0); // Regresa al menu (index 0)
    }
}