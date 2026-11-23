using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class SonidosUI : MonoBehaviour
{
    public static SonidosUI instance;

    [Header("Audio de Interfaz")]
    public AudioClip sonidoClick;

    private AudioSource audioSource;

    void Awake()
    {
        // Evita duplicados si regresas a la escena inicial
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        // Busca todos los botones de la nueva escena (incluidos los de paneles ocultos)
        Button[] botones = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button boton in botones)
        {
            boton.onClick.RemoveListener(ReproducirSonido);
            boton.onClick.AddListener(ReproducirSonido);
        }
    }

    public void ReproducirSonido()
    {
        if (sonidoClick != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }
    }
}