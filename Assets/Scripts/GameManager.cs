using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public BarraVida barraVida;
    public TextMeshProUGUI textoDatos;

    public int datos = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        ActualizarUI();
    }

    public void SumarDatos(int cantidad)
    {
        datos += cantidad;
        ActualizarUI();
    }

    public void ActualizarUI()
    {
        if (textoDatos != null)
            textoDatos.text = " x " + datos;

        Player jugador = FindAnyObjectByType<Player>();

        if (jugador != null && barraVida != null)
        {
            barraVida.ActualizarBarra(jugador.ObtenerVidaActual());
        }
    }
}