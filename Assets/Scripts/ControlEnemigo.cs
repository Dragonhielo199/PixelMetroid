using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ControlEnemigo : MonoBehaviour
{

    [Header("Movimiento")]
    public float velocidad = 2f;
    private Vector2 posicionInicial;
    public Vector2 posicionFinal;

    [SerializeField] private float tolerancia = 0.01f; 

    private Rigidbody2D fisica;
    private bool movimientoHaciaArriba = true;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }

    private void FixedUpdate()
    {

        if (velocidad <= 0)
        {
            return;
        }
        else 
        {
            
        }

        Vector2 posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;
        posicionObjetivo.x = posicionInicial.x;

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            movimientoHaciaArriba = !movimientoHaciaArriba;
            posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;

        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player")) return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.ReaparecerJugador();
        }
        else
        {
            Debug.LogError("El objeto Player necesita ControlJugador en la raíz");
        }
    }
}