using UnityEngine;
using TMPro;

public class Puntuacion : MonoBehaviour
{
    public TMP_Text textoPuntos;
    private int puntos = 0;

    public void SumarPuntos(int cantidad)
    {
        puntos += cantidad;
        textoPuntos.text = "Puntos: " + puntos;
    }
}