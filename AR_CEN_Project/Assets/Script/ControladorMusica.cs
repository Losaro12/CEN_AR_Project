using UnityEngine;

public class ControladorMusica : MonoBehaviour
{
    private static ControladorMusica instance;
    public static ControladorMusica Instancia => instance;

    private AudioSource fuenteMusica;

    private const string PREF_VOLUMEN = "cen_volumen_musica";
    private const string PREF_SILENCIADA = "cen_musica_silenciada";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            fuenteMusica = GetComponent<AudioSource>();
            CargarPreferencias();
        }
        else
        {
            // Si entra a la escena del menú y ya existe un ControladorMusica activo,
            // destruimos la copia nueva para evitar conflictos de referencias en la UI.
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Cambia el volumen de la música en tiempo real en la escena actual.
    /// </summary>
    public void SetVolumen(float valor)
    {
        // Aseguramos que siempre aplique los cambios sobre la instancia real que tiene el DontDestroyOnLoad
        if (instance != null && instance != this)
        {
            instance.SetVolumen(valor);
            return;
        }

        if (fuenteMusica != null)
        {
            fuenteMusica.volume = Mathf.Clamp01(valor);
            GuardarPreferencias();
        }
    }

    /// <summary>
    /// Silencia o activa la música en tiempo real en la escena actual.
    /// </summary>
    public void SetMute(bool silenciar)
    {
        if (instance != null && instance != this)
        {
            instance.SetMute(silenciar);
            return;
        }

        if (fuenteMusica != null)
        {
            fuenteMusica.mute = silenciar;
            GuardarPreferencias();
        }
    }

    private void GuardarPreferencias()
    {
        if (fuenteMusica == null) return;

        PlayerPrefs.SetFloat(PREF_VOLUMEN, fuenteMusica.volume);
        PlayerPrefs.SetInt(PREF_SILENCIADA, fuenteMusica.mute ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        if (fuenteMusica == null) return;

        if (PlayerPrefs.HasKey(PREF_VOLUMEN))
            fuenteMusica.volume = PlayerPrefs.GetFloat(PREF_VOLUMEN);

        if (PlayerPrefs.HasKey(PREF_SILENCIADA))
            fuenteMusica.mute = PlayerPrefs.GetInt(PREF_SILENCIADA) == 1;
    }

    public float VolumenActual => fuenteMusica != null ? fuenteMusica.volume : 0f;
    public bool EstaSilenciada => fuenteMusica != null && fuenteMusica.mute;
}