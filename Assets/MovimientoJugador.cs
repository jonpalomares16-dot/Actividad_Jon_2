using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour

{
    public float velocidad = 5f;
    public float fuerzaSalto = 6f;
    public float gravedad = -20f;

    private CharacterController controlador;
    private float velocidadVertical;
    private PlataformaMovil plataformaActual;


    void Start()
    {
        controlador = GetComponent<CharacterController>();
    }


    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        Vector3 direccion = Vector3.zero;

        if (teclado.wKey.isPressed)
        {
            direccion.z += 1;
        }
        if (teclado.sKey.isPressed)
        {
            direccion.z -= 1;
        }
        if (teclado.dKey.isPressed)
        {
            direccion.x += 1;
        }
        if (teclado.aKey.isPressed)
        {
            direccion.x -= 1;
        }
        if (controlador.isGrounded && velocidadVertical < 0)
        {
            velocidadVertical = -2f;
        }
        if (controlador.isGrounded && teclado.spaceKey.wasPressedThisFrame)
        {
            velocidadVertical = fuerzaSalto;
        }

        velocidadVertical += gravedad * Time.deltaTime;
        Vector3 movimiento = direccion.normalized * velocidad;
        movimiento.y = velocidadVertical;
        Vector3 desplazamiento = movimiento * Time.deltaTime;

        if (plataformaActual != null && velocidadVertical <= 0f)
        {
            desplazamiento += plataformaActual.Desplazamiento;
        }

        plataformaActual = null;
        controlador.Move(desplazamiento);
    }
    void OnControllerColliderHit(ControllerColliderHit choque)
    {
        if (choque.normal.y > 0.5f && velocidadVertical <= 0f)
        {
            plataformaActual = choque.collider.GetComponent<PlataformaMovil>();
        }
    }
    public void VolverAlInicio(Vector3 posicionInicial)
    {
        controlador.enabled = false;
        transform.position = posicionInicial;
        velocidadVertical = 0f;
        plataformaActual = null;
        controlador.enabled = true;

    }


}
