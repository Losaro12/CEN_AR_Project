using UnityEngine;
using UnityEngine.Events;
using Vuforia;

/// <summary>
/// Va en cada ImageTarget (Fasat-Bravo, Fasat-Charlie, etc.).
/// Restaurar() oculta el satélite que está en pantalla (los que no se han escaneado
/// no se tocan), detiene su voz y dispara el evento "Al Restaurar".
/// El modelo reaparece cuando la tarjeta sale de vista y vuelve a quedar rastreada.
/// Con "Mostrar Logs" activado, escribe en la Console qué estado ve Vuforia,
/// para poder diagnosticar si algo no reaparece.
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

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Vector3 escalaInicial;

    private bool configuracionOk;
    private bool oculto;
    private bool salioDeVista;
    private Vuforia.Status ultimoEstado;

    private void Awake()
    {
        observador = GetComponent<ObserverBehaviour>();
        voz = GetComponent<VozSatelite>();

        if (modelo == null || modelo == gameObject)
        {
            Debug.LogError("RestaurarSatelite en '" + name + "': el campo Modelo debe ser el HIJO " +
                           "con el modelo 3D, no el ImageTarget. Si no, se apagaría el rastreo de la tarjeta.", this);
            configuracionOk = false;
            return;
        }

        configuracionOk = true;
        posicionInicial = modelo.transform.localPosition;
        rotacionInicial = modelo.transform.localRotation;
        escalaInicial = modelo.transform.localScale;
    }

    private void Update()
    {
        if (!configuracionOk || !oculto || observador == null) return;

        Vuforia.Status estado = observador.TargetStatus.Status;

        if (estado != ultimoEstado)
        {
            ultimoEstado = estado;
            Log("estado de rastreo = " + estado + (salioDeVista ? " (ya salió de vista)" : ""));
        }

        if (estado != Vuforia.Status.TRACKED)
            salioDeVista = true;       // la tarjeta salió de vista (o quedó en extended/limited)
        else if (salioDeVista)
            Mostrar();                 // volvió a quedar bien rastreada: reaparece el modelo
    }

    /// <summary>Llamado por el botón Restaurar (a través de RestaurarManager).</summary>
    public void Restaurar()
    {
        if (!configuracionOk) return;

        // Si este satélite no está en pantalla, el botón no lo toca
        if (!EstaVisible())
        {
            Log("Restaurar ignorado (este satélite no está en pantalla)");
            return;
        }

        if (voz != null)
            voz.Detener();

        alRestaurar.Invoke();

        ReiniciarTransform();
        modelo.SetActive(false);

        oculto = true;
        salioDeVista = false;
        ultimoEstado = observador != null ? observador.TargetStatus.Status : Vuforia.Status.NO_POSE;

        Log("Restaurar -> modelo oculto. Estado actual = " + ultimoEstado +
            ". Saca la tarjeta de cuadro y vuelve a mostrarla para que reaparezca.");
    }

    /// <summary>
    /// Ya no hace falta conectarlo a "On Target Found", pero si está conectado
    /// no estorba: muestra el modelo si estaba oculto por el botón.
    /// </summary>
    public void OnTargetEncontrado()
    {
        if (configuracionOk && oculto)
        {
            Log("evento On Target Found -> mostrando modelo");
            Mostrar();
        }
    }

    private bool EstaVisible()
    {
        if (!modelo.activeSelf) return false;
        if (observador == null) return true;

        Vuforia.Status estado = observador.TargetStatus.Status;
        return estado == Vuforia.Status.TRACKED || estado == Vuforia.Status.EXTENDED_TRACKED;
    }

    private void Mostrar()
    {
        oculto = false;
        salioDeVista = false;

        ReiniciarTransform();
        modelo.SetActive(true);

        // Seguro extra: asegura que el modelo se vea y se pueda tocar
        foreach (Renderer r in modelo.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
        foreach (Collider c in modelo.GetComponentsInChildren<Collider>(true)) c.enabled = true;

        Log("modelo mostrado de nuevo");
    }

    private void ReiniciarTransform()
    {
        modelo.transform.localPosition = posicionInicial;
        modelo.transform.localRotation = rotacionInicial;
        modelo.transform.localScale = escalaInicial;
    }

    private void Log(string mensaje)
    {
        if (mostrarLogs)
            Debug.Log("[Restaurar] " + name + ": " + mensaje, this);
    }
}