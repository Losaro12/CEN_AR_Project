using UnityEngine;

/// <summary>
/// Aplica el volumen de voz configurado en Ajustes y baja la música (ducking)
/// mientras suena la voz. Debe apuntar al MISMO AudioSource que usa
/// ControlSubtitulos > Audio Locucion.
///
/// Por defecto NO reproduce la voz al escanear: eso lo hace el toque sobre el
/// satélite (RotacionYSubtitulos). Marca "Reproducir Al Escanear" solo si quieres
/// la voz automática al reconocer la tarjeta.
/// </summary>
public class VozSatelite : MonoBehaviour
{
    [Header("El MISMO AudioSource de ControlSubtitulos > Audio Locucion")]
    [SerializeField] private AudioSource voz;

    [Header("Opcional: voz automática al escanear (sin tocar el satélite)")]
    [SerializeField] private bool reproducirAlEscanear = false;
    [SerializeField] private bool reiniciarAlReencontrar = false;

    [Header("Depuración")]
    [SerializeField] private bool mostrarLogs = true;

    private bool yaInicio = false;
    private bool estabaReproduciendo = false;

    private void Start()
    {
        // Estos dos valores sobreviven al cambio de escena. Si un menú de pausa
        // los dejó activados antes de volver al menú, la escena nueva quedaría
        // sin sonido o congelada, así que se reinician al entrar.
        AudioListener.pause = false;
        Time.timeScale = 1f;

        Log("escena iniciada. " + Estado());
    }

    private void Update()
    {
        if (voz == null) return;

        // Volumen de voz configurado en Ajustes, aplicado en tiempo real
        if (ControladorVoz.Instancia != null)
            voz.volume = ControladorVoz.Instancia.VolumenVoz;

        // Avisa a la música cuando la voz empieza o termina, para bajarla/subirla
        bool reproduciendoAhora = voz.isPlaying;

        if (reproduciendoAhora != estabaReproduciendo)
        {
            estabaReproduciendo = reproduciendoAhora;
            Log((reproduciendoAhora ? "la voz EMPEZÓ. " : "la voz TERMINÓ. ") + Estado());

            if (ControladorMusica.Instancia != null)
                ControladorMusica.Instancia.SetDucking(reproduciendoAhora);
        }
    }

    private void OnDestroy()
    {
        // Si se sale de la escena con la voz sonando, la música no debe quedar baja
        if (estabaReproduciendo && ControladorMusica.Instancia != null)
            ControladorMusica.Instancia.SetDucking(false);
    }

    public void OnTargetEncontrado()
    {
        if (!reproducirAlEscanear || voz == null) return;

        if (reiniciarAlReencontrar)
        {
            voz.Stop();
            voz.Play();
        }
        else if (yaInicio)
        {
            voz.UnPause();
        }
        else
        {
            voz.Play();
            yaInicio = true;
        }
    }

    public void OnTargetPerdido()
    {
        if (!reproducirAlEscanear || voz == null) return;
        voz.Pause();
    }

    /// <summary>Detiene la voz y reinicia su estado. Lo usa el botón Restaurar.</summary>
    public void Detener()
    {
        if (voz != null)
            voz.Stop();

        yaInicio = false;
    }

    private string Estado()
    {
        string volumenVoz = ControladorVoz.Instancia != null
            ? ControladorVoz.Instancia.VolumenVoz.ToString("0.00")
            : "sin ControladorVoz";

        return "volumenVoz=" + volumenVoz +
               ", mute=" + (voz != null && voz.mute) +
               ", AudioListener.pause=" + AudioListener.pause +
               ", AudioListener.volume=" + AudioListener.volume.ToString("0.00") +
               ", timeScale=" + Time.timeScale;
    }

    private void Log(string mensaje)
    {
        if (mostrarLogs)
            Debug.Log("[Voz] " + name + ": " + mensaje, this);
    }
}

