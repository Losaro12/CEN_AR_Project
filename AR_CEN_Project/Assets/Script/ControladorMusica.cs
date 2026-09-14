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
            
            instance = this;
            DontDestroyOnLoad(gameObject);  

            fuenteMusica = GetComponent<AudioSource>();
            CargarPreferencias();
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    public void SetVolumen(float valor)
    {
        fuenteMusica.volume = valor;
        GuardarPreferencias();
    }

    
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

    
    public static ControladorMusica Instancia => instance;
    public float VolumenActual => fuenteMusica != null ? fuenteMusica.volume : 0f;
    public bool EstaSilenciada => fuenteMusica != null && fuenteMusica.mute;
}