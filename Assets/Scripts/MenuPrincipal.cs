using UnityEngine;
using UnityEngine.SceneManagement; // Obligatorio para cambiar de escena

public class MenuPrincipal : MonoBehaviour
{
    // Método para cargar el primer nivel
    public void Jugar()
    {
        // Cambia "Nivel 1" por el nombre exacto de tu primera escena
        SceneManager.LoadScene("Nivel 1");
    }

    // Método para cerrar el juego
    public void Salir()
    {
        Debug.Log("Saliendo del juego..."); // Muestra un mensaje en la consola de Unity
        Application.Quit(); // Cierra el juego (solo funciona en el juego ya exportado/.exe)
    }
}