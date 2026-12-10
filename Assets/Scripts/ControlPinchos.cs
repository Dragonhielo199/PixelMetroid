using UnityEngine;
using UnityEngine.Tilemaps;

public class ControlPinchos : MonoBehaviour
{
    [SerializeField] private float tiempoActivo = 2f;
    [SerializeField] private float tiempoInactivo = 2f;

    private TilemapRenderer renderizador;
    private TilemapCollider2D colisionador;

    private bool activo = true;
    private float temporizador = 0f;

    private void Awake()
    {
        renderizador = GetComponent<TilemapRenderer>();
        colisionador = GetComponent<TilemapCollider2D>();
    }

    private void Update()
    {
        temporizador += Time.deltaTime;

        if (activo && temporizador >= tiempoActivo)
        {
            CambiarEstado();
        }
        else if (!activo && temporizador >= tiempoInactivo)
        {
            CambiarEstado();
        }
    }

    private void CambiarEstado()
    {
        activo = !activo;

        renderizador.enabled = activo;
        colisionador.enabled = activo;

        temporizador = 0f;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (activo && collision.gameObject.CompareTag("Player"))
        {
            MovimientoJugador jugador = collision.GetComponent<MovimientoJugador>();

            if (jugador != null)
            {
                jugador.QuitarVidas();
            }
        }
    }
}