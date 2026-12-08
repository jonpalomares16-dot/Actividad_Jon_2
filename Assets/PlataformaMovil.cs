using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlataformaMovil : MonoBehaviour
{
    private Vector3 inicio;
    public Vector3 Desplazamiento { get; private set; }

    void Start()
    {
        inicio = transform.position;
    }

    void Update()
    {
        Vector3 posicionAnterior = transform.position;
        float distancia = Mathf.PingPong(Time.timeSinceLevelLoad * 2f, 4f);

        transform.position = inicio + Vector3.right * distancia;
        Desplazamiento = transform.position - posicionAnterior;
    }
} 