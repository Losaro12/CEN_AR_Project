using UnityEngine;

public class ControladorMusica : MonoBehaviour
{
    private static ControladorMusica instance;

    private AudioSource fuenteMusica;

    private const string PREF_VOLUMEN = "cen_volumen_musica";
    private const string PREF_SILENCIADA = "cen_musica_silenciada";

    private void Awake()
    {
        if (instance == null)
        {
            // evita a que se duplique
            instance = this;
            DontDestroyOnLoad(gameObject);  //hace que el objeto sobreviva al cambio de escena

            fuenteMusica = GetComponent<AudioSource>();
            CargarPreferencias();
        }
        else
        {
            Destroy(gameObject); //destruye el duplicado
        }
    }

    /// <summary>Conectar al Slider de música, evento On Value Changed (Single).</summary>
    public void SetVolumen(float valor)
    {
        fuenteMusica.volume = valor;
        GuardarPreferencias();
    }

    /// <summary>Conectar al Toggle "Silenciar música", evento On Value Changed (Boolean).</summary>
    public void SetMute(bool silenciar)
    {
        fuenteMusica.mute = silenciar;
        GuardarPreferencias();
    }

    private void GuardarPreferencias()
    {
        PlayerPrefs.SetFloat(PREF_VOLUMEN, fuenteMusica.volume);
        PlayerPrefs.SetInt(PREF_SILENCIADA, fuenteMusica.mute ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        if (PlayerPrefs.HasKey(PREF_VOLUMEN))
            fuenteMusica.volume = PlayerPrefs.GetFloat(PREF_VOLUMEN);

        if (PlayerPrefs.HasKey(PREF_SILENCIADA))
            fuenteMusica.mute = PlayerPrefs.GetInt(PREF_SILENCIADA) == 1;
    }

    /// <summary>
    /// Útil para que el Slider/Toggle del panel de Ajustes muestren el valor
    /// guardado al abrirse. Ejemplo: sliderMusica.value = ControladorMusica.Instancia.VolumenActual;
    /// </summary>
    public static ControladorMusica Instancia => instance;
    public float VolumenActual => fuenteMusica != null ? fuenteMusica.volume : 0f;
    public bool EstaSilenciada => fuenteMusica != null && fuenteMusica.mute;
}