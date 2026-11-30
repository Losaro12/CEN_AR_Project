using UnityEngine;
using UnityEngine.Events;
using Vuforia;

/// <summary>
/// Va en cada ImageTarget (Fasat-Bravo, Fasat-Charlie, etc.).
/// Restaurar() devuelve el modelo 3D a su rotación inicial sin ocultarlo,
/// detiene su voz y dispara el evento "Al Restaurar".
/// </summary>
public class RestaurarSatelite : MonoBehaviour
{
    [Header("El HIJO con el modelo 3D (ej: Bravo_0.1). NO el ImageTarget.")]
    [SerializeField] private GameObject modelo;

    [Header("Se ejecuta al presionar Restaurar (ej: RotacionYSubtitulos.ReiniciarEstado)")]
    [SerializeField] private UnityEvent alRestaurar;

    [Header("Depuración")]
    [SerializeField] private bool mostrarLogs = true;

    private ObserverBehaviour observador;
    private VozSatelite voz;

    private Quaternion rotacionInicial;
    private bool configuracionOk;

    private void Awake()
    {
        observador = GetComponent<ObserverBehaviour>();
        voz = GetComponent<VozSatelite>();

        if (modelo == null || modelo == gameObject)
        {
            Debug.LogError("RestaurarSatelite en '" + name + "': el campo Modelo debe ser el HIJO " +
                           "con el modelo 3D, no el ImageTarget.", this);
            configuracionOk = false;
            return;
        }

        configuracionOk = true;
        rotacionInicial = modelo.transform.localRotation;
    }

    /// <summary>Llamado por el botón Restaurar (a través de RestaurarManager).</summary>
    public void Restaurar()
    {
        if (!configuracionOk) return;

        // Si el modelo o su ImageTarget no están activos/rastreados, no lo tocamos
        if (!EstaActivoEnEscena())
        {
            Log("Restaurar ignorado (este satélite no está activo/rastreado)");
            return;
        }

        if (voz != null)
            voz.Detener();

        alRestaurar.Invoke();

        modelo.transform.localRotation = rotacionInicial;

        Log("Rotación restablecida a su valor inicial (el modelo sigue visible).");
    }

    private bool EstaActivoEnEscena()
    {
        if (!modelo.activeInHierarchy) return false;
        if (observador == null) return true;

        Vuforia.Status estado = observador.TargetStatus.Status;
        return estado == Vuforia.Status.TRACKED || estado == Vuforia.Status.EXTENDED_TRACKED;
    }

    private void Log(string mensaje)
    {
        if (mostrarLogs)
            Debug.Log("[Restaurar] " + name + ": " + mensaje, this);
    }
}