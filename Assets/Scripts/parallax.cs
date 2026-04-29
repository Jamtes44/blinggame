using UnityEngine;

public class parallax : MonoBehaviour
{
    // Estas variables DEBEN ser public para que aparezcan en el Inspector
    public GameObject camara; 
    public float efectoParallax; 

    private float longitud, posicionInicial;

    void Start()
    {
        posicionInicial = transform.position.x;
        longitud = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void FixedUpdate()
    {
        if (camara != null)
        {
            float distancia = (camara.transform.position.x * (1 - efectoParallax));
            transform.position = new Vector3(posicionInicial + distancia, transform.position.y, transform.position.z);
        }
    }
}