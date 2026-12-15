using System;
using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    [SerializeField, Range(1, 10)] private int puntos  = 2;

    [SerializeField] private AudioClip recogerSonido;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.IncrementarPuntos(puntos);
            
            int powerUpsRestantes = GameObject.FindGameObjectsWithTag("PowerUp").Length - 1;
            bool esUltimo = powerUpsRestantes == 0;

            jugador.ActualizarPowerUps(powerUpsRestantes);

            AudioSource audioJugador = jugador.GetComponent<AudioSource>();
            if (recogerSonido != null && audioJugador != null) { audioJugador.PlayOneShot(recogerSonido); }

            Destroy(gameObject);

            if (esUltimo) { jugador.Victoria(); }
        }
        else
        {
            Debug.LogError("El objeto Player necesita un componente MovimientoJugador");
        }
    }
}