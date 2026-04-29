using UnityEngine;

public class gestor_escena : MonoBehaviour
{
    // Arrastra el panel aquí en el Inspector (ya que están en la misma escena, sí te dejará)
    public GameObject panel_muerte; 

    // Esta función será llamada por el jugador cuando muera
    public void mostrar_mensaje_muerte()
    {
        if (panel_muerte != null)
        {
            panel_muerte.SetActive(true);
        }
    }
}