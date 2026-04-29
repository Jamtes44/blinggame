using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class menu_principal : MonoBehaviour
{
    // Función para el botón New Game
    public void NuevoJuego()
    {
        // Carga la siguiente escena en el orden de Build (tu nivel 1)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // Función para el botón Salir
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego..."); // Solo se ve en el editor
        Application.Quit(); // Cierra la aplicación (solo funciona en el build final)
    }
}