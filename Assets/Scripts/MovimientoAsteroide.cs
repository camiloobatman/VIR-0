using UnityEngine;

public class MovimientoAsteroide : MonoBehaviour
{
    // Variables de control directas y garantizadas
    private float velocidadIzquierda = 3.5f;
    private float amplitud = 0.6f;
    private float frecuencia = 2.5f;

    private float posicionYInicial;
    private float tiempo;

    void Start()
    {
        // Guardamos la altura de inicio
        posicionYInicial = transform.position.y;

        // Evitamos que todos los asteroides se muevan idénticos
        tiempo = Random.Range(0f, 10f);
    }

    void Update()
    {
        // 1. Desplazamiento constante a la izquierda usando Translate
        transform.Translate(Vector3.left * velocidadIzquierda * Time.deltaTime, Space.World);

        // 2. Control de oscilación vertical suave
        tiempo += Time.deltaTime;
        float desfaseY = Mathf.Sin(tiempo * frecuencia) * amplitud;

        // 3. Aplicamos la ondulación vertical manteniendo la posición X actual
        Vector3 nuevaPosicion = transform.position;
        nuevaPosicion.y = posicionYInicial + desfaseY;
        transform.position = nuevaPosicion;
    }
}