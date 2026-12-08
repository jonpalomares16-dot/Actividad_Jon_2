using UnityEngine;

public class Bateria : MonoBehaviour
{
    public AudioClip sonidoRecogida;

    void OnTriggerEnter(Collider otro)
    {
        Puntuacion puntuacion = otro.GetComponent<Puntuacion>();

        if (puntuacion != null)
        {
            puntuacion.SumarPuntos(10);

            AudioSource audioJugador = otro.GetComponent<AudioSource>();

            if (audioJugador != null && sonidoRecogida != null)
            {
                audioJugador.PlayOneShot(sonidoRecogida);
            }

            Destroy(gameObject);
        }
    }
}