using UnityEngine;

public class ZeppelinIzquierdaDerecha : MonoBehaviour
{
    public float velocidad = 2f;

    void Update()
    {
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);
    }
}