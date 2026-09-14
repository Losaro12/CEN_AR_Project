using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseManager : MonoBehaviour
{
    [Header("Escena a la que vuelve el botón 'Menú Principal'")]
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";

    [Header("UI")]
    [SerializeField] private GameObject panelPausa;

    [Header("Opcional: referencia al AudioSource de la voz explicativa")]
    [SerializeField] private AudioSource audioVoz;

    [Header("Opcional: pausar el AR mientras el menú está abierto")]
    [SerializeField] private bool pausarTrackingAR = false;
    [SerializeField] private Behaviour componenteARAPausar; // ej: el script de tracking o la propia ARCamera

    private bool pausado = false;

    private void Start()
    {
        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado)
                OnContinuarClick();
            else
                OnPausaClick();
        }
    }

    public void OnPausaClick()
    {
        pausado = true;

        if (panelPausa != null)
            panelPausa.SetActive(true);

        if (audioVoz != null && audioVoz.isPlaying)
            audioVoz.Pause();

        if (pausarTrackingAR && componenteARAPausar != null)
            componenteARAPausar.enabled = false;
    }

    public void OnContinuarClick()
    {
        pausado = false;

        if (panelPausa != null)
            panelPausa.SetActive(false);

        if (audioVoz != null)
            audioVoz.UnPause();

        if (pausarTrackingAR && componenteARAPausar != null)
            componenteARAPausar.enabled = true;
    }

    public void OnVolverMenuClick()
    {
        
        SceneManager.LoadScene(escenaMenuPrincipal);
    }

    public void OnAjustesClick()
    {
        
        Debug.Log("Abrir panel de ajustes (pendiente de implementar según tu panel local)");
    }
}