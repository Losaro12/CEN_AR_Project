using UnityEngine;
using UnityEngine.UI;

public class ControlSliderVolumen : MonoBehaviour
{
    private Slider slider;

    private void Start()
    {
        slider = GetComponent<Slider>();

        if (ControladorMusica.Instancia != null)
        {
            // Sincroniza la posición visual del Slider con el volumen real al abrir el menú
            slider.value = ControladorMusica.Instancia.VolumenActual;

            // Escucha los cambios del slider y los aplica directamente a la instancia global activa
            slider.onValueChanged.AddListener(ControladorMusica.Instancia.SetVolumen);
        }
    }

    private void OnDestroy()
    {
        if (slider != null && ControladorMusica.Instancia != null)
        {
            slider.onValueChanged.RemoveListener(ControladorMusica.Instancia.SetVolumen);
        }
    }
}