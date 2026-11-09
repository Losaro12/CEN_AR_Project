using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Galería 3D: muestra al costado la descripción del satélite seleccionado, con
/// efecto de máquina de escribir. A diferencia de ControlSubtitulos, el texto
/// se queda en pantalla al terminar de escribirse.
///
/// IMPORTANTE: ponlo en un objeto que esté SIEMPRE activo (por ejemplo un objeto
/// vacío "GaleriaManager"), NO dentro del panel de descripción, porque el panel
/// se apaga y un objeto apagado no puede ejecutar la animación.
/// </summary>
public class DescripcionGaleria : MonoBehaviour
{
    [System.Serializable]
    public class FichaSatelite
    {
        public string nombre;
        [TextArea(4, 12)] public string descripcion;
    }

    [Header("UI")]
    [SerializeField] private GameObject panelDescripcion;
    [SerializeField] private TMP_Text textoNombre;        // opcional: título de la ficha
    [SerializeField] private TMP_Text textoDescripcion;

    [Header("Efecto máquina de escribir")]
    [Tooltip("Letras por segundo. Más alto = escribe más rápido.")]
    [SerializeField] private float caracteresPorSegundo = 45f;

    [Header("Fichas (0 = Bravo, 1 = Charlie, 2 = SUCHAI-1, 3 = Delta)")]
    [SerializeField]
    private List<FichaSatelite> fichas = new List<FichaSatelite>
    {
        new FichaSatelite
        {
            nombre = "FASat-Bravo (1998)",
            descripcion = "El Programa FaSat nace en la década de 1990 impulsado por la Fuerza Aérea de Chile (FACh) con el objetivo estratégico de convertir el espacio exterior en un recurso clave para el desarrollo nacional mediante la observación terrestre y la teledetección.\n\nFASat-Bravo (1998) es una copia de FASat-Alfa (1995), este sí logró estar operativo."
        },
        new FichaSatelite
        {
            nombre = "FASat-Charlie / SSOT (2011)",
            descripcion = "Fruto del desarrollo iniciado por la FACh en los años 90 con el Programa FaSat, el FaSat-Charlie representa la consolidación de la teledetección nacional, surgido como sucesor directo tras el aprendizaje del FaSat-Alfa (1995) y los datos operativos del FaSat-Bravo (1998).\n\nEste satélite marcó el paso definitivo hacia la observación terrestre de alta precisión, sentando el precedente directo para la actual constelación del Centro Espacial Nacional."
        },
        new FichaSatelite
        {
            nombre = "SUCHAI-1 (2017)",
            descripcion = "Desarrollado por la Universidad de Chile y lanzado en 2017, el SUCHAI-1 (un nanosatélite CubeSat) fue el primer satélite diseñado y construido íntegramente en el país.\n\nSu misión científica demostró la viabilidad de la tecnología espacial civil autónoma y de bajo costo para medir radiación ionosférica y probar sistemas en órbita."
        },
        new FichaSatelite
        {
            nombre = "FASat-Delta (2023)",
            descripcion = "Lanzado el 12 de junio de 2023 a bordo de un cohete Falcon 9 de SpaceX, el FASat-Delta representa el salto tecnológico hacia la observación óptica de alta resolución y el inicio del Sistema Nacional Satelital (SNSat).\n\nEste microsatélite de 90 kg duplicó la capacidad de captura y precisión respecto a su antecesor (FaSat-Charlie), inaugurando la era de constelaciones modernas de uso dual (defensa y desarrollo civil)."
        }
    };

    private Coroutine escritura;

    private void Start()
    {
        // Al abrir la galería todavía no hay satélite elegido: panel oculto
        OcultarDescripcion();
    }

    /// <summary>
    /// Conectar al On Click () del botón de cada satélite, con el número de su ficha
    /// (0 = Bravo, 1 = Charlie, 2 = SUCHAI-1, 3 = Delta).
    /// </summary>
    public void MostrarDescripcion(int indice)
    {
        if (indice < 0 || indice >= fichas.Count)
        {
            Debug.LogWarning("DescripcionGaleria: no existe la ficha " + indice, this);
            return;
        }

        FichaSatelite ficha = fichas[indice];

        if (panelDescripcion != null)
            panelDescripcion.SetActive(true);

        if (textoNombre != null)
            textoNombre.text = ficha.nombre;

        if (escritura != null)
            StopCoroutine(escritura);

        escritura = StartCoroutine(Escribir(ficha.descripcion));
    }

    /// <summary>Conectar al botón Volver (y al de Menú Principal si hace falta).</summary>
    public void OcultarDescripcion()
    {
        if (escritura != null)
        {
            StopCoroutine(escritura);
            escritura = null;
        }

        if (textoNombre != null)
            textoNombre.text = "";

        if (textoDescripcion != null)
            textoDescripcion.text = "";

        if (panelDescripcion != null)
            panelDescripcion.SetActive(false);
    }

    private IEnumerator Escribir(string texto)
    {
        textoDescripcion.text = texto;
        textoDescripcion.maxVisibleCharacters = 0;
        textoDescripcion.ForceMeshUpdate();

        int total = textoDescripcion.textInfo.characterCount;
        float espera = 1f / Mathf.Max(1f, caracteresPorSegundo);

        // WaitForSecondsRealtime: sigue funcionando aunque algún menú deje el timeScale en 0
        for (int i = 1; i <= total; i++)
        {
            textoDescripcion.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(espera);
        }

        textoDescripcion.maxVisibleCharacters = 99999;
        escritura = null;
    }
}
