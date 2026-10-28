using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public class MenuManager : MonoBehaviour
{
    [Header("Nombres de escenas (deben coincidir con Build Settings)")]
    [SerializeField] private string escenaGaleria3D = "Galeria3D";
    [SerializeField] private string escenaEscaner = "SampleScene"; 

    [Header("Paneles superpuestos")]
    [SerializeField] private GameObject panelAjustes;
    [SerializeField] private GameObject panelInfo;

    [Header("Controles de Ajustes")]
    [SerializeField] private Slider sliderVolumen;
    [SerializeField] private TMP_Dropdown dropdownTamanoFuente; 

    [Header("Referencia opcional al texto que cambia de tama�o (ej: subt�tulos o textos de ficha)")]
    [SerializeField] private TMP_Text[] textosEscalables;

    private const string PREF_VOLUMEN = "cen_volumen";
    private const string PREF_FUENTE = "cen_tamano_fuente";

    private void Start()
    {
        
        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);

        CargarPreferencias();
    }

   

    public void OnGaleriaClick()
    {
        SceneManager.LoadScene(escenaGaleria3D);
    }

    public void OnEscanerClick()
    {
        SceneManager.LoadScene(escenaEscaner);
    }

   

    public void OnAjustesClick()
    {
        if (panelInfo != null) panelInfo.SetActive(false);
        if (panelAjustes != null) panelAjustes.SetActive(true);
    }

    public void OnCerrarAjustes()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
        GuardarPreferencias();
    }

    public void OnVolumenCambiado(float valor)
    {
        AudioListener.volume = valor;
    }

    public void OnTamanoFuenteCambiado(int indice)
    {
      
        float escala = indice == 0 ? 0.8f : indice == 1 ? 1f : 1.3f;

        if (textosEscalables != null)
        {
            foreach (var texto in textosEscalables)
            {
                if (texto != null)
                    texto.fontSize = texto.fontSize * escala;
            }
        }
    }

   

    public void OnInfoClick()
    {
        if (panelAjustes != null) panelAjustes.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(true);
    }

    public void OnCerrarInfo()
    {
        if (panelInfo != null) panelInfo.SetActive(false);
    }

    

    private void GuardarPreferencias()
    {
        if (sliderVolumen != null)
            PlayerPrefs.SetFloat(PREF_VOLUMEN, sliderVolumen.value);

        if (dropdownTamanoFuente != null)
            PlayerPrefs.SetInt(PREF_FUENTE, dropdownTamanoFuente.value);

        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        if (sliderVolumen != null && PlayerPrefs.HasKey(PREF_VOLUMEN))
        {
            float vol = PlayerPrefs.GetFloat(PREF_VOLUMEN);
            sliderVolumen.value = vol;
            AudioListener.volume = vol;
        }

        if (dropdownTamanoFuente != null && PlayerPrefs.HasKey(PREF_FUENTE))
        {
            dropdownTamanoFuente.value = PlayerPrefs.GetInt(PREF_FUENTE);
        }
}
    
      public void OnSalirClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    

}    
        

