using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigoPatrulla : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;

    [Header("Detección")]
    [SerializeField] private bool patrullaAutomatica = true;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private float distanciaPared = 0.2f;
    [SerializeField] private float distanciaSuelo = 0.3f;
    [SerializeField] private float distanciaBorde = 0.05f;

    private bool paredDelante;
    private bool sueloDelante;

    private Rigidbody2D fisica;
    private Collider2D colisionador;
    private Vector3 escalaOriginal;

    private bool movimientoHaciaDerecha = true;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        colisionador = GetComponent<Collider2D>();
        escalaOriginal = transform.localScale;
    }

    private bool DetectarPared()
    {
        Vector2 direccion = movimientoHaciaDerecha ? Vector2.right : Vector2.left;

        return Physics2D.Raycast(
            colisionador.bounds.center,
            direccion,
            colisionador.bounds.extents.x + distanciaPared,
            capaSuelo
        );
    }

    private bool DetectarSuelo()
    {
        Vector2 direccion = movimientoHaciaDerecha ? Vector2.right : Vector2.left;

        Vector2 origen = colisionador.bounds.center;

        origen.x += direccion.x *
            (colisionador.bounds.extents.x + distanciaBorde);

        origen.y = colisionador.bounds.min.y + 0.05f;

        return Physics2D.Raycast(
            origen,
            Vector2.down,
            distanciaSuelo,
            capaSuelo
        );
    }

    private void GirarEnemigo()
    {
        if (movimientoHaciaDerecha)
        {
            transform.localScale = new Vector3(-Mathf.Abs(escalaOriginal.x), escalaOriginal.y, escalaOriginal.z);
        }
        else
        {
            transform.localScale = escalaOriginal;
        }
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player")) return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.QuitarVidas();
        }
        else
        {
            Debug.LogError("El objeto Player necesita MovimientoJugador");
        }
    }

    private void FixedUpdate()
    {
        if (velocidad <= 0)
        {
            return;
        }

        if (DetectarPared() || !DetectarSuelo())
        {
            movimientoHaciaDerecha = !movimientoHaciaDerecha;
        }

        Vector2 direccion = movimientoHaciaDerecha ? Vector2.right : Vector2.left;

        fisica.MovePosition(
            fisica.position + direccion * velocidad * Time.fixedDeltaTime
        );

        GirarEnemigo();
    }

    private void OnDrawGizmosSelected()
    {
        Collider2D colliderEnemigo = GetComponent<Collider2D>();

        if (colliderEnemigo == null) return;

        Vector2 direccion = movimientoHaciaDerecha ? Vector2.right : Vector2.left;

        Gizmos.color = Color.red;

        Gizmos.DrawRay(
            colliderEnemigo.bounds.center,
            direccion * (colliderEnemigo.bounds.extents.x + distanciaPared)
        );

        Vector2 origen = colliderEnemigo.bounds.center;

        origen.x += direccion.x * (colliderEnemigo.bounds.extents.x + distanciaBorde);

        origen.y = colliderEnemigo.bounds.min.y + 0.05f;

        Gizmos.color = Color.green;

        Gizmos.DrawRay(
            origen,
            Vector2.down * distanciaSuelo
        );
    }
}