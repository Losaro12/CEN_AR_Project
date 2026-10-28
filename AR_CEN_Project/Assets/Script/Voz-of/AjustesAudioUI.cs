using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Va en el PanelAjustes del MainMenu. Conecta el slider de música, el toggle de
/// silenciar música y el slider de voz con los controladores que sobreviven entre
/// escenas (ControladorMusica y ControladorVoz).
///
/// Por qué hace falta:
/// 1) Al volver al MainMenu, Unity crea una copia nueva de esos controladores y la
///    destruye al instante, porque ya existe el original. Los eventos conectados a
///    mano en el Inspector quedan apuntando a esa copia muerta.
/// 2) Si un evento del Inspector se eligió desde "Static Parameters" (el que muestra
///    una casilla con un número), manda SIEMPRE ese número fijo (0) en vez del valor
///    del slider, y deja el volumen en cero.
/// Aquí los eventos se conectan por código, siempre al controlador real, y los
/// controles muestran el valor real cada vez que se abre el panel.
/// Los eventos viejos del Inspector se apagan solos al iniciar.
/// </summary>
public class AjustesAudioUI : MonoBehaviour
{
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Toggle toggleSilenciarMusica;
    [SerializeField] private Slider sliderVoz;

    private void Awake()
    {
        if (sliderMusica != null)
        {
            DesactivarEventosViejos(sliderMusica.onValueChanged);
            sliderMusica.onValueChanged.AddListener(valor =>
            {
                if (ControladorMusica.Instancia != null)
                    ControladorMusica.Instancia.SetVolumen(valor);
            });
        }

        if (toggleSilenciarMusica != null)
        {
            DesactivarEventosViejos(toggleSilenciarMusica.onValueChanged);
            toggleSilenciarMusica.onValueChanged.AddListener(silenciar =>
            {
                if (ControladorMusica.Instancia != null)
                    ControladorMusica.Instancia.SetMute(silenciar);
            });
        }

        if (sliderVoz != null)
        {
            DesactivarEventosViejos(sliderVoz.onValueChanged);
            sliderVoz.onValueChanged.AddListener(valor =>
            {
                if (ControladorVoz.Instancia != null)
                    ControladorVoz.Instancia.SetVolumen(valor);
            });
        }
    }

    // Cada vez que se abre el panel, los controles muestran el valor real
    // (sin disparar los eventos, para no volver a guardar lo mismo).
    private void OnEnable()
    {
        if (sliderMusica != null && ControladorMusica.Instancia != null)
            sliderMusica.SetValueWithoutNotify(ControladorMusica.Instancia.VolumenActual);

        if (toggleSilenciarMusica != null && ControladorMusica.Instancia != null)
            toggleSilenciarMusica.SetIsOnWithoutNotify(ControladorMusica.Instancia.EstaSilenciada);

        if (sliderVoz != null && ControladorVoz.Instancia != null)
            sliderVoz.SetValueWithoutNotify(ControladorVoz.Instancia.VolumenVoz);
    }

    /// <summary>
    /// Apaga los eventos que quedaron conectados a mano en el Inspector de este
    /// control, para que no pisen el valor real con un número fijo.
    /// </summary>
    private void DesactivarEventosViejos(UnityEventBase evento)
    {
        for (int i = 0; i < evento.GetPersistentEventCount(); i++)
            evento.SetPersistentListenerState(i, UnityEventCallState.Off);
    }
}