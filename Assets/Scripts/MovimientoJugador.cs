
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
    private int saltosRealizados = 0;

    [Header("Doble Salto")]
    public bool dobleSaltoDesbloqueado = false;
    private bool sueloAnterior;


    [Header("Chequeo del suelo")]
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask capaSuelo;

    private SpriteRenderer renderizador;
    private Rigidbody2D fisica; // Controla la física del jugador.
    private Vector2 entradaMovimiento; // Guarda el movimiento del jugador.
    private bool tocandoSuelo; // Indica si el jugador está en el suelo.

    [Header("Animaciones")]
    [SerializeField] private Animator animador;

    [Header("Puntuación")]
    [SerializeField] private int puntuacion;

    [Header("Salud")]
    [SerializeField] private int vidas = 3;
    public int Vidas => vidas; // atributo solo lectura 
    private Color colorOriginal;
    [SerializeField, Min(0.01f)] private float segundosInvulnerable = 3f;
    private Boolean vulnerable = true;

    [Header("Tiempo")]
    [SerializeField] private int tiempoLimiteNivel = 300;
    [SerializeField] private int tiempoEmpleado;
    private float tiempoInicio;
    private float tiempoReal;

    [Header("Audio")]
    [SerializeField] private AudioClip saltoSonido;
    [SerializeField] private AudioClip vidasSonido;
    private AudioSource efectoSonido;

    [Header("HUD")]
    [SerializeField] private ControlHUD controlHUD;

    [SerializeField] private GameObject mensajeDobleSalto;
    [SerializeField] private float duracionMensaje = 4f;


    private Vector3 escalaOriginal;

    private ControlDatosJuego controlDatosJuego;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        escalaOriginal = transform.localScale;
        renderizador = GetComponent<SpriteRenderer>();
        efectoSonido = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (renderizador != null)
            colorOriginal = renderizador.color;
        else
            Debug.LogError("El jugador no tiene el objeto SpriteRenderer");

        tiempoInicio = Time.time;

        controlDatosJuego = ControlDatosJuego.Instancia;
        if (controlDatosJuego == null)
        {
            Debug.LogError("Añade DatosJuego al nivel");
        }
        else
        {
            controlDatosJuego.ReiniciarPartida();
        }

        if (controlHUD != null)
        {
            controlHUD.setVida(vidas);
            controlHUD.setTiempo(tiempoLimiteNivel);
            controlHUD.setPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        }
    }

    private void Update()
    {
        SaltoJugador();

        GirarJugador();

        AnimarJugador();

        ComprobarFinJuegoTiempo();
    }

    private void ComprobarFinJuegoTiempo()
    {

        tiempoReal = Time.time - tiempoInicio;

        tiempoEmpleado = Mathf.FloorToInt(tiempoReal);

        if (controlHUD != null)
        {
            controlHUD.setTiempo(Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado));
        }

        if (tiempoEmpleado >= tiempoLimiteNivel) 
        {
            FinJuego();
            return;
        }
    }

    private void SaltoJugador() 
    {
        entradaMovimiento = XMovement.action.ReadValue<Vector2>();

        tocandoSuelo = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundDistance,
            capaSuelo
        );

        if (tocandoSuelo && fisica.linearVelocity.y <= 0.01f) 
        {
            saltosRealizados = 0;
        }

        int saltosPermitidos = dobleSaltoDesbloqueado ? 2 : 1;

        if (jump.action.WasPressedThisFrame() && saltosRealizados < saltosPermitidos)
        {
            saltoPendiente = true;
        }
    }

    private void GirarJugador()
    {
        if (entradaMovimiento.x < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(escalaOriginal.x),
                escalaOriginal.y,
                escalaOriginal.z
            );
        }
        else if (entradaMovimiento.x > 0)
        {
            transform.localScale = escalaOriginal;
        }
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
        else if (Mathf.Abs(fisica.linearVelocity.x) > 0.1f)
        {
            animador.Play("JugadorCorriendo");
        }
        else
        {
            animador.Play("JugadorParado");
        }
    }

    private void FixedUpdate()
    {
        MoverJugador();
    }

    private void MoverJugador() 
    {
        fisica.linearVelocity = new Vector2(
            entradaMovimiento.x * velocity,
            fisica.linearVelocity.y
        );

        if (saltoPendiente)
        {
            fisica.linearVelocity = new Vector2(fisica.linearVelocity.x, 0f);

            fisica.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            saltosRealizados++;

            if (saltoSonido != null && efectoSonido != null) { efectoSonido.PlayOneShot(saltoSonido); }
        }

        saltoPendiente = false;
    }

    private void OnEnable()
    {
        if (XMovement == null || XMovement.action == null)
        {
            Debug.LogError("Asigna la acción de movimiento en el Inspector.");
            enabled = false;
            return;
        }

        XMovement.action.Enable();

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

    public void IncrementarPuntos(int cantidad) 
    {
        if (cantidad <= 0) return;

        puntuacion += cantidad;
    }

    public void QuitarVidas()
    {
        if (!vulnerable) return;

        vulnerable = false;

        vidas--;

        if (vidasSonido != null) { efectoSonido.PlayOneShot(vidasSonido); }

        if (controlHUD != null)
        {
            controlHUD.setVida(vidas);
        }

        if (renderizador != null) 
        {
            renderizador.color = Color.blue;
        }


        if (vidas <= 0) 
        {
            FinJuego();
            return;
        }

        Invoke(nameof(HacerVulnerable), segundosInvulnerable);
    }

    private void HacerVulnerable() 
    {
        vulnerable = true;
        if (renderizador != null)
            renderizador.color = colorOriginal;
    } 

    private void FinJuego()
    {
        if (controlDatosJuego == null) 
        {
            Debug.LogError("Falta el objeto ControlDatosJuego para poder guardar el resultado de la partida", this);
            return;
        }

        controlDatosJuego.GuardarResultado(false, 0);
        SceneManager.LoadScene("FinNivel");
    }

    public void Victoria() 
    {
        puntuacion = vidas * 100 + Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado);

        saltoPendiente = false;
        fisica.linearVelocity = Vector2.zero;

        controlDatosJuego.GuardarResultado(true, puntuacion);
        SceneManager.LoadScene("FinNivel");
    }

    public void DesbloquearDobleSalto() 
    {
        if (!dobleSaltoDesbloqueado)
        {
            dobleSaltoDesbloqueado = true;
            mensajeDobleSalto.SetActive(true);

            Invoke(nameof(OcultarMensaje), duracionMensaje);
        }

    }

    private void OcultarMensaje()
    {
        mensajeDobleSalto.SetActive(false);
    }

    public void ActualizarPowerUps(int cantidad)
    {
        if (controlHUD != null)
        {
            controlHUD.setPowerUps(cantidad);
        }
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