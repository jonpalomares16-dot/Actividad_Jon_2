using UnityEngine;
using TMPro;

public class VidasJugador : MonoBehaviour
{
    public TMP_Text textoVidas;

    private int vidas = 3;
    private Vector3 posicionInicial;
    private MovimientoJugador movimiento;

    void Start()
    {
        posicionInicial = transform.position;
        movimiento = GetComponent<MovimientoJugador>();
        textoVidas.text = "Vidas: " + vidas;
    }

    void Update()
    {
        if (vidas > 0 && transform.position.y < -5f)
        {
            vidas--;
            movimiento.Vol­verAlInicio(posicionInicial);

            textoVidas.text = "Vidas: " + vidas;

            if (vidas == 0)
            {
                textoVidas.text = "Vidas: 0 - Fin de partida";
                movimiento.enabled = false;
            }
        }
    }
}