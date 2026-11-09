using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GaleriaEscenaManager : MonoBehaviour
{
    [Header("Paneles de UI")]
    public GameObject panelMenuGaleria; // Panel con los botones Bravo, Charlie, Delta
    public GameObject panelVisor3D;     // Panel con el t�tulo y el bot�n Volver

    [Header("Modelos 3D")]
    [Tooltip("0 = Fasat-Bravo, 1 = Fasat-Charlie, 2 = Fasat-Delta")]
    public GameObject[] modelosSatelites;

    [Header("UI Texto")]
    public TextMeshProUGUI textoTituloSatelite;

    [Header("Descripción (máquina de escribir)")]
    public DescripcionGaleria descripcion;

    private int indiceActual = -1;

    void Start()
    {
        MostrarMenuSeleccion();
    }

    public void AbrirModelo(int indice)
    {
        if (indice < 0 || indice >= modelosSatelites.Length) return;

        indiceActual = indice;

        // Activar solo el sat�lite elegido
        for (int i = 0; i < modelosSatelites.Length; i++)
        {
            bool esElSeleccionado = (i == indice);
            modelosSatelites[i].SetActive(esElSeleccionado);
        }

        // Actualizar t�tulo en pantalla
        if (textoTituloSatelite != null)
        {
            textoTituloSatelite.text = modelosSatelites[indice].name.Replace("_", " ");
        }

        panelMenuGaleria.SetActive(false);
        panelVisor3D.SetActive(true);

         panelMenuGaleria.SetActive(false);
        panelVisor3D.SetActive(true);

        if (descripcion != null)
            descripcion.MostrarDescripcion(indice);
    }

    public void MostrarMenuSeleccion()
    {
        // Apagar todos los modelos
        for (int i = 0; i < modelosSatelites.Length; i++)
        {
            if (modelosSatelites[i] != null)
                modelosSatelites[i].SetActive(false);
        }

        indiceActual = -1;

        if (panelMenuGaleria != null) panelMenuGaleria.SetActive(true);
        if (panelVisor3D != null) panelVisor3D.SetActive(false);
        if (panelMenuGaleria != null) panelMenuGaleria.SetActive(true);
        if (panelVisor3D != null) panelVisor3D.SetActive(false);

        if (descripcion != null)
            descripcion.OcultarDescripcion();
    }

    public void VolverAlEscenaMainMenu(string nombreEscenaMenu)
    {
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}
