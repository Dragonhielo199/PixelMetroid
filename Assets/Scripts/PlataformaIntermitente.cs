using UnityEngine;
using UnityEngine.Tilemaps;

public class PlataformaIntermitente : MonoBehaviour
{
    [SerializeField] private float tiempoVisible = 2f;
    [SerializeField] private float tiempoInvisible = 2f;

    private TilemapRenderer renderizador;
    private TilemapCollider2D colisionador;

    private bool visible = true;
    private float temporizador = 0f;

    private void Awake()
    {
        renderizador = GetComponent<TilemapRenderer>();
        colisionador = GetComponent<TilemapCollider2D>();
    }

    private void Update()
    {
        temporizador += Time.deltaTime;

        if (visible && temporizador >= tiempoVisible)
        {
            CambiarEstado();
        }
        else if (!visible && temporizador >= tiempoInvisible)
        {
            CambiarEstado();
        }
    }

    private void CambiarEstado()
    {
        visible = !visible;

        renderizador.enabled = visible;
        colisionador.enabled = visible;

        temporizador = 0f;
    }
}