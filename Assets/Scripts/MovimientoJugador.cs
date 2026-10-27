
using System;
using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity;
    [SerializeField] private InputActionReference XMovement;

    [Header("Salto")]
    [SerializeField] private InputActionReference jump;
    public float jumpForce = 5f;

    private Vector2 entradaX;

    private Boolean saltoPendiente;

    [Header("Chequeo del suelo")]

    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask capaSuelo;



    private Rigidbody2D fisica;
    private Vector2 entradaMovimiento;
    private Boolean tocandoSuelo;

    [SerializeField] private Animator animador;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        entradaMovimiento = XMovement.action.ReadValue<Vector2>();

        tocandoSuelo = Physics2D.Raycast(transform.position, Vector2.down, groundDistance, capaSuelo);

        if (jump.action.WasPressedThisFrame() && tocandoSuelo)
        {
            saltoPendiente = true;
        }

        AnimarJugador();
    }

    private void AnimarJugador()
    {
        if (animador == null)
        {
            return;
        }

        if (!tocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        else if (Math.Abs(fisica.linearVelocity.x) > 0.1f)
        {
            Debug.Log("Corriendo");
            animador.Play("JugadorCorriendo");
        }
        else
        {
            animador.Play("JugadorParado");
        }
    }

    private void FixedUpdate()
    {
        fisica.linearVelocity = new Vector2(entradaMovimiento.x * velocity, fisica.linearVelocity.y);

        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        saltoPendiente = false;

    }

    private void OnEnable() //Se ejecuta mientras el juego esta "activado", activando respectivamente las opciones necesarias para que no se corrompa todo
    {
        if (XMovement == null || XMovement.action == null)
        {

            Debug.LogError("Aún no se ha asignado una tecla, habilite una en el mapa de acciones correspondiente");
            enabled = false;
            return;

        }

        XMovement.action.Enable();

        if (jump == null || jump.action == null)
        {

            Debug.LogError("Aún no se ha asignado una tecla, habilite una en el mapa de acciones correspondiente");
            enabled = false;
            return;

        }

        jump.action.Enable();
    }

    private void OnDisable() //Se ejecuta mientras el juego esta "desactivado", desahibilitando opciones necesarias para que no se corrompa todo
    {
        if (XMovement != null && XMovement.action != null)
        {
            XMovement.action.Disable();
        }

        {
            if (jump != null && jump.action != null)
            {
                jump.action.Disable();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawRay(transform.position, Vector2.down * groundDistance);
    }
}