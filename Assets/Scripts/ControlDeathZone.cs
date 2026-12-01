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

        Matrix4x4 matrizAnterior = Gizmos.matrix;

        Gizmos.matrix = zona.transform.localToWorldMatrix;

        Gizmos.color = new Color(1f, 0f, 0f, 0.25f);

        Gizmos.DrawCube(
            zona.offset,
            zona.size
        );

        Gizmos.matrix = matrizAnterior;
    }
}
