using UnityEngine;
using TMPro;

public class ControladorGaleria : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí el objeto de texto que tiene tu script EfectoMaquinaEscribir.")]
    public EfectoMaquinaEscribir maquinaEscribir;

    [Header("Textos de los Satélites")]
    [TextArea(3, 5)] public string descCharlie = "FaSAT-Charlie: Satélite chileno de observación de la Tierra lanzado en 2011, utilizado para agricultura y gestión de emergencias.";
    [TextArea(3, 5)] public string descBravo = "FaSAT-Bravo: Segundo satélite del sistema espacial chileno, enfocado en teleobservación y estudios científicos.";
    [TextArea(3, 5)] public string descSuchai = "SUCHAI-1: Primer nanosatélite chileno desarrollado por la Universidad de Chile, lanzado al espacio en 2017.";
    [TextArea(3, 5)] public string descDelta = "FaSAT-Delta: Satélite avanzado de observación terrestre de la red chilena, incorporando alta resolución óptica.";

    // Método auxiliar para cambiar el texto y disparar el efecto
    private void AsignarYAnimarTexto(string nuevaDescripcion)
    {
        if (maquinaEscribir != null && maquinaEscribir.textoPro != null)
        {
            // 1. Cambiamos el texto en el componente de TextMeshPro
            maquinaEscribir.textoPro.text = nuevaDescripcion;

            // 2. Disparamos la animación de máquina de escribir y el sonido
            maquinaEscribir.IniciarEfecto();
        }
        else
        {
            Debug.LogWarning("Falta asignar el componente EfectoMaquinaEscribir o su variable textoPro.");
        }
    }

    // Métodos llamados por los botones de la UI
    public void MostrarCharlie()
    {
        AsignarYAnimarTexto(descCharlie);
    }

    public void MostrarBravo()
    {
        AsignarYAnimarTexto(descBravo);
    }

    public void MostrarSuchai()
    {
        AsignarYAnimarTexto(descSuchai);
    }

    public void MostrarDelta()
    {
        AsignarYAnimarTexto(descDelta);
    }
}