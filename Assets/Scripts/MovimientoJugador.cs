
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [Header("Movimiento")]
    public float velocity;
    [SerializeField] private InputActionReference XMovement;

    [Header("Salto")]
    [SerializeField] private InputActionReference jump;
    public float jumpForce = 5f;


    private bool saltoPendiente; // Indica si hay un salto pendiente.

    [Header("Chequeo del suelo")]
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask capaSuelo;

    private Rigidbody2D fisica; // Controla la física del jugador.
    private Vector2 entradaMovimiento; // Guarda el movimiento del jugador.
    private bool tocandoSuelo; // Indica si el jugador está en el suelo.

    [Header("Animaciones")]
    [SerializeField] private Animator animador;

    // Guarda la escala original para invertir al jugador sin alterar su tamaño.
    private Vector3 escalaOriginal;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        escalaOriginal = transform.localScale;
    }

    private void Update()
    {
        // Lee la entrada de movimiento.
        entradaMovimiento = XMovement.action.ReadValue<Vector2>();

        // Comprueba si hay suelo debajo del jugador.
        tocandoSuelo = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundDistance,
            capaSuelo
        );

        // Solicita un salto si se pulsa el botón estando en el suelo.
        if (jump.action.WasPressedThisFrame() && tocandoSuelo)
        {
            saltoPendiente = true;
        }

        // Cambia la orientación según la dirección del movimiento.
        GirarJugador();

        // Actualiza la animación correspondiente.
        AnimarJugador();
    }

    private void GirarJugador()
    {
        // Si se mueve a la izquierda, invierte la escala horizontal.
        if (entradaMovimiento.x < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(escalaOriginal.x),
                escalaOriginal.y,
                escalaOriginal.z
            );
        }
        // Si se mueve a la derecha, recupera la orientación original.
        else if (entradaMovimiento.x > 0)
        {
            transform.localScale = escalaOriginal;
        }
    }

    private void AnimarJugador()
    {
        // Evita errores si no se ha asignado un Animator.
        if (animador == null)
        {
            return;
        }

        // Reproduce la animación de salto mientras está en el aire.
        if (!tocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        // Reproduce la animación de correr si se mueve horizontalmente.
        else if (Mathf.Abs(fisica.linearVelocity.x) > 0.1f)
        {
            animador.Play("JugadorCorriendo");
        }
        // Si no se mueve, reproduce la animación de estar parado.
        else
        {
            animador.Play("JugadorParado");
        }
    }

    private void FixedUpdate()
    {
        // Aplica la velocidad horizontal sin modificar la vertical.
        fisica.linearVelocity = new Vector2(
            entradaMovimiento.x * velocity,
            fisica.linearVelocity.y
        );

        // Aplica el impulso del salto cuando está pendiente.
        if (saltoPendiente)
        {
            fisica.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );
        }

        // Evita que el mismo salto se ejecute varias veces.
        saltoPendiente = false;
    }

    private void OnEnable()
    {
        // Comprueba que la acción de movimiento esté asignada.
        if (XMovement == null || XMovement.action == null)
        {
            Debug.LogError("Asigna la acción de movimiento en el Inspector.");
            enabled = false;
            return;
        }

        XMovement.action.Enable();

        // Comprueba que la acción de salto esté asignada.
        if (jump == null || jump.action == null)
        {
            Debug.LogError("Asigna la acción de salto en el Inspector.");
            enabled = false;
            return;
        }

        jump.action.Enable();
    }

    private void OnDisable()
    {
        // Desactiva las acciones de entrada al deshabilitar el script.
        if (XMovement != null && XMovement.action != null)
        {
            XMovement.action.Disable();
        }

        if (jump != null && jump.action != null)
        {
            jump.action.Disable();
        }
    }

    public void ReaparecerJugador()
    {
        fisica.position = (Vector2)spawnPoint.position;
        fisica.linearVelocity = Vector2.zero;
    }

    private void OnDrawGizmosSelected()
    {
        // Dibuja en rojo el alcance de la comprobación del suelo.
        Gizmos.color = Color.red;
        Gizmos.DrawRay(
            transform.position,
            Vector2.down * groundDistance
        );
    }
}