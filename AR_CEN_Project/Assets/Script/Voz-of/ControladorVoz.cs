using UnityEngine;


public class ControladorVoz : MonoBehaviour
{
    private static ControladorVoz instance;
    public static ControladorVoz Instancia => instance;

    private const string PREF_VOLUMEN_VOZ = "cen_volumen_voz";

    [Range(0f, 1f)]
    [SerializeField] private float volumenPorDefecto = 1f;

    public float VolumenVoz { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            CargarPreferencias();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVolumen(float valor)
    {
        VolumenVoz = valor;
        PlayerPrefs.SetFloat(PREF_VOLUMEN_VOZ, valor);
        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        VolumenVoz = PlayerPrefs.HasKey(PREF_VOLUMEN_VOZ)
            ? PlayerPrefs.GetFloat(PREF_VOLUMEN_VOZ)
            : volumenPorDefecto;
    }
}