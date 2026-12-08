using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Vuforia;

/// <summary>
/// Va en cada ImageTarget (Fasat-Bravo, Fasat-Charlie etc )
///
/// Restaurar() devuelve el modelo 3D a su rotación inicial sin ocultarlo,
/// detiene su voz y dispara el evento "Al Restaurar".
///
/// Qué pasa al PERDER la tarjeta (campo "Modo Persistencia"):
///   - Desaparecer:        comportamiento normal de Vuforia, el satélite se oculta.
///   - QuedarseEnSuLugar:  el satélite sigue visible donde se vio por última vez.
///                         Con Extended Tracking activo en el ImageTarget, Vuforia sigue
///                         ubicándolo en el espacio aunque se mueva la cámara.
///   - SeguirCamara:       el satélite se pega a la cámara (queda fijo en la pantalla).
/// Si se vuelve a encontrar su tarjeta, regresa a ella. Si se encuentra OTRO satélite,
/// el anterior se oculta.
///
/// Conexiones en el Default Observer Event Handler del ImageTarget:
///   On Target Found -> RestaurarSatelite.OnTargetEncontrado
///   On Target Lost  -> RestaurarSatelite.OnTargetPerdido
/// </summary>
public class RestaurarSatelite : MonoBehaviour
{
    public enum ModoPersistencia
    {
        Desaparecer,
        QuedarseEnSuLugar,
        SeguirCamara
    }

    // Todos los satélites de la escena, para soltar el anterior al encontrar otro
    private static readonly List<RestaurarSatelite> todos = new List<RestaurarSatelite>();

    [Header("El HIJO con el modelo 3D (ej: Bravo_0.1). NO el ImageTarget.")]
    [SerializeField] private GameObject modelo;

    [Header("Qué pasa con el satélite cuando se pierde la tarjeta")]
    [SerializeField] private ModoPersistencia modoPersistencia = ModoPersistencia.QuedarseEnSuLugar;

    [Header("Se ejecuta al presionar Restaurar (ej: RotacionYSubtitulos.ReiniciarEstado)")]
    [SerializeField] private UnityEvent alRestaurar;

    [Header("Depuración")]
    [SerializeField] private bool mostrarLogs = true;

    private ObserverBehaviour observador;
    private VozSatelite voz;

    private Transform padreOriginal;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Vector3 escalaInicial;
    private Quaternion rotacionRelativaCamara = Quaternion.identity;

    private bool configuracionOk;
    private bool visto;              // la tarjeta se encontró al menos una vez
    private bool enCamara;           // el modelo está pegado a la cámara
    private bool mantenidoVisible;   // el modelo se queda visible en su último lugar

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
        padreOriginal = modelo.transform.parent != null ? modelo.transform.parent : transform;
        posicionInicial = modelo.transform.localPosition;
        rotacionInicial = modelo.transform.localRotation;
        escalaInicial = modelo.transform.localScale;
    }

    private void OnEnable()
    {
        todos.Add(this);
    }

    private void OnDisable()
    {
        todos.Remove(this);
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

        // Pegado a la cámara, la rotación inicial se mide respecto a la cámara
        modelo.transform.localRotation = enCamara ? rotacionRelativaCamara : rotacionInicial;

        Log("Rotación restablecida a su valor inicial (el modelo sigue visible).");
    }

    /// <summary>Conectar a "On Target Found" del Default Observer Event Handler.</summary>
    public void OnTargetEncontrado()
    {
        if (!configuracionOk) return;
        visto = true;

        // Si otro satélite había quedado visible o pegado a la cámara, se suelta
        foreach (RestaurarSatelite otro in todos.ToArray())
        {
            if (otro != this)
                otro.Soltar();
        }

        if (enCamara)
        {
            // Estaba pegado a la cámara: vuelve a su tarjeta
            VolverAlPadre();
            PonerVisible(true);
            Log("tarjeta encontrada de nuevo: el satélite vuelve a la tarjeta");
        }
        else if (mantenidoVisible)
        {
            // Estaba quieto en su último lugar: la tarjeta lo retoma
            mantenidoVisible = false;
            Log("tarjeta encontrada de nuevo: el satélite vuelve a seguir la tarjeta");
        }
    }

    /// <summary>Conectar a "On Target Lost" del Default Observer Event Handler.</summary>
    public void OnTargetPerdido()
    {
        // "visto" evita que se active al iniciar la escena: Vuforia avisa "perdido"
        // una vez al arrancar, antes de haber encontrado nada.
        if (!configuracionOk || !visto || enCamara || mantenidoVisible) return;

        switch (modoPersistencia)
        {
            case ModoPersistencia.QuedarseEnSuLugar:
                // El handler de Vuforia ya ocultó el modelo: se vuelve a mostrar donde estaba
                mantenidoVisible = true;
                PonerVisible(true);
                Log("tarjeta perdida: el satélite se queda en su último lugar");
                break;

            case ModoPersistencia.SeguirCamara:
                PegarACamara();
                break;

            case ModoPersistencia.Desaparecer:
                break;
        }
    }

    private void PegarACamara()
    {
        Camera camara = Camera.main;
        if (camara == null)
        {
            Debug.LogWarning("RestaurarSatelite: no hay cámara con el tag MainCamera.", this);
            return;
        }

        // Rotación inicial del satélite medida respecto a la cámara en este instante,
        // para que Restaurar sepa a qué orientación volver mientras está pegado a ella.
        rotacionRelativaCamara = Quaternion.Inverse(camara.transform.rotation) *
                                 (padreOriginal.rotation * rotacionInicial);

        // worldPositionStays = true: conserva el lugar y el tamaño en que se veía
        modelo.transform.SetParent(camara.transform, true);
        enCamara = true;
        PonerVisible(true);
        Log("tarjeta perdida: el satélite se queda pegado a la cámara");
    }

    private bool EstaActivoEnEscena()
    {
        if (!modelo.activeInHierarchy) return false;

        // Sin tarjeta, pero con el satélite todavía en pantalla
        if (enCamara || mantenidoVisible || observador == null) return true;

        Vuforia.Status estado = observador.TargetStatus.Status;
        return estado == Vuforia.Status.TRACKED || estado == Vuforia.Status.EXTENDED_TRACKED;
    }

    // Suelta el satélite y lo oculta (se encontró otro satélite)
    private void Soltar()
    {
        if (enCamara)
        {
            VolverAlPadre();
            PonerVisible(false);
            Log("soltado: se encontró otro satélite");
        }
        else if (mantenidoVisible)
        {
            mantenidoVisible = false;
            PonerVisible(false);
            Log("soltado: se encontró otro satélite");
        }
    }

    private void VolverAlPadre()
    {
        modelo.transform.SetParent(padreOriginal, false);
        modelo.transform.localPosition = posicionInicial;
        modelo.transform.localRotation = rotacionInicial;
        modelo.transform.localScale = escalaInicial;
        enCamara = false;
    }

    // Hace lo mismo que el handler de Vuforia: muestra u oculta el modelo sin apagar el objeto
    private void PonerVisible(bool visible)
    {
        foreach (Renderer render in modelo.GetComponentsInChildren<Renderer>(true))
            render.enabled = visible;

        foreach (Collider colision in modelo.GetComponentsInChildren<Collider>(true))
            colision.enabled = visible;

        foreach (Canvas lienzo in modelo.GetComponentsInChildren<Canvas>(true))
            lienzo.enabled = visible;
    }

    private void Log(string mensaje)
    {
        if (mostrarLogs)
            Debug.Log("[Restaurar] " + name + ": " + mensaje, this);
    }
}