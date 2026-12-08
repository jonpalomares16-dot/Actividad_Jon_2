using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalNivel : MonoBehaviour
{
    void OnTriggerEnter(Collider otro)
    {
        if (otro.GetComponent<MovimientoJugador>() != null)
        {
            SceneManager.LoadScene("Nivel2");
        }
    }
}