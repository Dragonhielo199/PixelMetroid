using TMPro;
using UnityEngine;

public class ControlFinNivel : MonoBehaviour
{

    [SerializeField] private TMP_Text mensajeFinal; 
    
    void Start()
    {
        if (mensajeFinal == null) 
        { 
            Debug.LogError("Asigna el TextMeshPro a mensajeFinal"); 
            return; 
        }

        ControlDatosJuego datosJuego = ControlDatosJuego.Instancia;

        mensajeFinal.text = datosJuego.HaGanado ? "¡Has ganado! \n Puntuación obtenida: " + datosJuego.Puntuacion
            : "Has perdido...";
    }
}
