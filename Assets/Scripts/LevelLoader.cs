using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public string nextSceneName;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Intentando cargar: [" + nextSceneName + "]");
            Debug.Log("Escena actual: " + SceneManager.GetActiveScene().name);

            SceneManager.LoadScene(nextSceneName);
        }
    }
}