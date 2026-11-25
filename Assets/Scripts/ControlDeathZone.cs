using UnityEngine;

public class ControlDeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            MovimientoJugador jugador = collision.GetComponent<MovimientoJugador>();

            if (jugador != null)
            {
                jugador.ReaparecerJugador();
                jugador.QuitarVidas();
            }
        }
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D zona = GetComponent<BoxCollider2D>();

        if (zona == null) return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.25f);

        Gizmos.DrawCube(
        zona.offset,
        new Vector3(zona.size.x, zona.size.y, 0.01f));
    }
}
