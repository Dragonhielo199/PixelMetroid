using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int puntos  = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.IncrementarPuntos(puntos);
            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("El objeto Player necesita un componente MovimientoJugador");
        }
    }
}