using UnityEngine;
public class camara : MonoBehaviour
{
    public Transform objetivo;      // Arrastra aquí a tu personaje
    public float suavizado = 0.125f; // Cuanto más pequeño, más suave el seguimiento
    public Vector3 offset;          // Distancia de separación (ej: 0, 5, -10)

    void LateUpdate()
    {
        if (objetivo != null)
        {
            // Calculamos la posición deseada
            Vector3 posicionDeseada = objetivo.position + offset;
            
            // Interpolamos de forma suave entre la posición actual y la deseada
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
            
            // Aplicamos la posición
            transform.position = posicionSuavizada;
        }
    }
}