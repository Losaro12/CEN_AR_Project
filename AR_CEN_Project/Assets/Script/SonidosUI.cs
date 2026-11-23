using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class SonidosUI : MonoBehaviour
{
    [Header("Audio de Interfaz")]
    public AudioClip sonidoClick;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Start()
    {
        // El parámetro 'true' incluye los botones que están dentro de paneles desactivados (como PanelVisor3D)
        Button[] botones = GetComponentsInChildren<Button>(true);

        foreach (Button boton in botones)
        {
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