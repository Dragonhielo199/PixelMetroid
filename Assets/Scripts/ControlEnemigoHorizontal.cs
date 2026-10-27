
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ControlEnemigoHorizontal : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    private Vector2 posicionInicial;
    public Vector2 posicionFinal;

    [SerializeField] private float tolerancia = 0.01f;

    private Rigidbody2D fisica;
    private bool movimientoHaciaDerecha = true;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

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

        Vector2 posicionObjetivo = movimientoHaciaDerecha ? posicionFinal : posicionInicial;
        posicionObjetivo.y = posicionInicial.y;

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            movimientoHaciaDerecha = !movimientoHaciaDerecha;
            posicionObjetivo = movimientoHaciaDerecha ? posicionFinal : posicionInicial;
            posicionObjetivo.y = posicionInicial.y;
        }

        fisica.MovePosition(
            Vector2.MoveTowards(
                fisica.position,
                posicionObjetivo,
                velocidad * Time.fixedDeltaTime
            )
        );
    }
}