using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform camara;
    public float velocidad = 0.5f;

    private Vector3 ultimaPosCamara;

    void Start()
    {
        ultimaPosCamara = camara.position;
    }

    void LateUpdate()
    {
        Vector3 delta = camara.position - ultimaPosCamara;

        transform.position += new Vector3(delta.x * velocidad, delta.y * velocidad, 0);

        ultimaPosCamara = camara.position;
    }
}