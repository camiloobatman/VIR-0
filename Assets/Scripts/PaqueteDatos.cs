using UnityEngine;

public class PaqueteDatos : MonoBehaviour
{
    public int valor = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<Player>() != null)
        {
            // Sumar puntos
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SumarDatos(valor);
            }

            // Efecto opcional (puedes añadir sonido o partículas aquí)
            Debug.Log("Recolectado +" + valor);

            Destroy(gameObject);
        }
    }
}