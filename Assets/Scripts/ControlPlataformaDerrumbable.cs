using UnityEngine;
using UnityEngine.Tilemaps;

public class PlataformaDerrumbable : MonoBehaviour
{
    [SerializeField] private float tiempoDerrumbe = 0.75f;
    [SerializeField] private float tiempoRegeneracion = 3f;

    private Tilemap tilemap;
    private TilemapRenderer render;
    private TilemapCollider2D collisionTilemap;

    private bool visible = true;
    private bool derrumbandose = false;
    private float temporizador = 0f;

    private Color colorOriginal;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        render = GetComponent<TilemapRenderer>();
        collisionTilemap = GetComponent<TilemapCollider2D>();

        colorOriginal = tilemap.color;
    }

    private void Update()
    {
        if (derrumbandose)
        {
            temporizador += Time.deltaTime;

            if (temporizador >= tiempoDerrumbe)
            {
                DerrumbarPlataforma();
            }
        }
        else if (!visible)
        {
            temporizador += Time.deltaTime;

            if (temporizador >= tiempoRegeneracion)
            {
                RegenerarPlataforma();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ComprobarJugador(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ComprobarJugador(collision);
    }

    private void ComprobarJugador(Collision2D collision)
    {
        if (visible && !derrumbandose &&
            collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contacto in collision.contacts)
            {
                if (contacto.normal.y < -0.5f)
                {
                    derrumbandose = true;
                    temporizador = 0f;

                    tilemap.color = Color.red;

                    break;
                }
            }
        }
    }

    private void DerrumbarPlataforma()
    {
        visible = false;
        derrumbandose = false;

        render.enabled = false;
        collisionTilemap.enabled = false;

        temporizador = 0f;
    }

    private void RegenerarPlataforma()
    {
        visible = true;

        render.enabled = true;
        collisionTilemap.enabled = true;

        tilemap.color = colorOriginal;

        temporizador = 0f;
    }
}