using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    private Image barra;

    public Sprite vida100;
    public Sprite vida80;
    public Sprite vida60;
    public Sprite vida40;
    public Sprite vida20;
    public Sprite vida0;

    private void Awake()
    {
        barra = GetComponent<Image>();
    }

    public void ActualizarBarra(int vida)
    {
        if (vida >= 9)
            barra.sprite = vida100;
        else if (vida >= 7)
            barra.sprite = vida80;
        else if (vida >= 5)
            barra.sprite = vida60;
        else if (vida >= 3)
            barra.sprite = vida40;
        else if (vida >= 1)
            barra.sprite = vida20;
        else
            barra.sprite = vida0;
    }
}