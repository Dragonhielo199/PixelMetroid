using UnityEngine;

public class ControlDesbloqueoDobleSalto : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    { 
        if (collision.CompareTag("Player")) 
        {
            MovimientoJugador jugador = collision.GetComponent<MovimientoJugador>();

            if (jugador != null && !jugador.dobleSaltoDesbloqueado) 
            {
                jugador.DesbloquearDobleSalto();

                Debug.Log("Doble Salto Desbloqueado");
            }
        }
    }
}

