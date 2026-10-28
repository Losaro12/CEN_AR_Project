using UnityEngine;

/// <summary>
/// Guarda el volumen global de las voces en off (compartido por todos los
/// satélites). No reproduce audio él mismo: cada VozSatelite lee
/// ControladorVoz.Instancia.VolumenVoz y lo aplica a su propio AudioSource.
/// Colócalo en un GameObject vacío en la escena MainMenu (puede ser el mismo
/// GameObject que ya tiene ControladorMusica, o uno nuevo).
/// </summary>
public class ControladorVoz : MonoBehaviour
{
    private static ControladorVoz instance;
    public static ControladorVoz Instancia => instance;

    private const string PREF_VOLUMEN_VOZ = "cen_volumen_voz";

    // Valor fijo en el código (no en el Inspector), para que un 0 puesto o guardado
    // por error en la escena no deje la voz muda.
    private const float VOLUMEN_POR_DEFECTO = 1f;

    public float VolumenVoz { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            CargarPreferencias();

            Debug.Log("[ControladorVoz] iniciado. Volumen cargado = " + VolumenVoz.ToString("0.00") +
                      (PlayerPrefs.HasKey(PREF_VOLUMEN_VOZ) ? " (estaba guardado en el equipo)" : " (valor por defecto)"), this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>Conectar al Slider de voz en el panel de Ajustes, On Value Changed (Single).</summary>
    public void SetVolumen(float valor)
    {
        // Si el volumen cambia solo, este mensaje (con su detalle en la Console) dice quién lo llamó
        Debug.Log("[ControladorVoz] SetVolumen(" + valor.ToString("0.00") + ")", this);

        VolumenVoz = valor;
        PlayerPrefs.SetFloat(PREF_VOLUMEN_VOZ, valor);
        PlayerPrefs.Save();
    }

    private void CargarPreferencias()
    {
        VolumenVoz = PlayerPrefs.HasKey(PREF_VOLUMEN_VOZ)
            ? PlayerPrefs.GetFloat(PREF_VOLUMEN_VOZ)
            : VOLUMEN_POR_DEFECTO;
    }
}