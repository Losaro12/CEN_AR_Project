using UnityEngine;
using System.Collections;

public class ControladorMusica : MonoBehaviour
{
    private static ControladorMusica instance;
    public static ControladorMusica Instancia => instance;

    private AudioSource fuenteMusica;

    [Header("Ducking (bajar música cuando habla la voz)")]
    [Range(0f, 1f)]
    [SerializeField] private float factorDucking = 0.35f; // 35% del volumen normal mientras habla
    [SerializeField] private float duracionTransicion = 0.4f; // segundos que tarda en bajar/subir

    private const string PREF_VOLUMEN = "cen_volumen_musica";
    private const string PREF_SILENCIADA = "cen_musica_silenciada";

    private float volumenBase = 0.5f; // el volumen "real" que el usuario configuró
    private bool agachada = false;
    private Coroutine corrutinaTransicion;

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

    /// <summary>Conectar al Slider de música, evento On Value Changed (Single).</summary>
    public void SetVolumen(float valor)
    {
        volumenBase = valor;
        AplicarVolumenInmediato();
        GuardarPreferencias();
    }

    /// <summary>Conectar al Toggle "Silenciar música", evento On Value Changed (Boolean).</summary>
    public void SetMute(bool silenciar)
    {
        fuenteMusica.mute = silenciar;
        GuardarPreferencias();
    }

    /// <summary>
    /// Llamar con true cuando empieza a hablar una voz, y con false cuando termina.
    /// Lo normal es llamarlo desde VozSatelite, no conectarlo a un botón de UI.
    /// </summary>
    public void SetDucking(bool activo)
    {
        if (agachada == activo) return; // ya está en ese estado, no repetir
        agachada = activo;

        if (corrutinaTransicion != null)
            StopCoroutine(corrutinaTransicion);

        float destino = volumenBase * (agachada ? factorDucking : 1f);
        corrutinaTransicion = StartCoroutine(TransicionVolumen(destino));
    }

    private IEnumerator TransicionVolumen(float destino)
    {
        float inicio = fuenteMusica.volume;
        float t = 0f;

        while (t < duracionTransicion)
        {
            t += Time.deltaTime;
            fuenteMusica.volume = Mathf.Lerp(inicio, destino, t / duracionTransicion);
            yield return null;
        }

        fuenteMusica.volume = destino;
    }

    private void AplicarVolumenInmediato()
    {
        if (fuenteMusica == null) return;
        // Si justo está agachada por una voz, mantenla agachada pero recalculada
        // sobre el nuevo volumenBase; si no, aplica el volumen normal.
        fuenteMusica.volume = volumenBase * (agachada ? factorDucking : 1f);
    }

    private void GuardarPreferencias()
    {
        PlayerPrefs.SetFloat(PREF_VOLUMEN, volumenBase);
        PlayerPrefs.SetInt(PREF_SILENCIADA, fuenteMusica.mute ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        if (PlayerPrefs.HasKey(PREF_VOLUMEN))
            volumenBase = PlayerPrefs.GetFloat(PREF_VOLUMEN);

        fuenteMusica.volume = volumenBase;

        if (PlayerPrefs.HasKey(PREF_SILENCIADA))
            fuenteMusica.mute = PlayerPrefs.GetInt(PREF_SILENCIADA) == 1;
    }

    public float VolumenActual => volumenBase;
    public bool EstaSilenciada => fuenteMusica != null && fuenteMusica.mute;
}