using UnityEngine;


/// Va en cada ImageTarget (Fasat-Bravo, Fasat-Charlie, etc.).
/// Restaurar() quita el satélite de la pantalla aunque la tarjeta siga a la vista,
/// detiene su voz y deja el modelo con su rotación/escala originales.
/// Al volver a escanear la tarjeta (sacarla y volver a enfocarla), el modelo
/// reaparece desde cero gracias a OnTargetEncontrado().
/// </summary>
public class RestaurarSatelite : MonoBehaviour
{
    [Header("El hijo con el modelo 3D (ej: Fasat_BravoModel)")]
    [SerializeField] private GameObject modelo;

    private VozSatelite voz;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Vector3 escalaInicial;

    private void Awake()
    {
        voz = GetComponent<VozSatelite>();

        // Guarda cómo está el modelo al inicio para poder dejarlo igual al restaurar
        posicionInicial = modelo.transform.localPosition;
        rotacionInicial = modelo.transform.localRotation;
        escalaInicial = modelo.transform.localScale;
    }

    /// <summary>Llamado por el botón Restaurar (a través de RestaurarManager).</summary>
    public void Restaurar()
    {
        if (voz != null)
            voz.Detener();

        ReiniciarTransform();
        modelo.SetActive(false);
    }

    
    /// Conectar a "On Target Found" del Default Observer Event Handler.
    /// Si el modelo estaba oculto por el botón, lo vuelve a mostrar limpio.
    /// </summary>
    public void OnTargetEncontrado()
    {
        if (!modelo.activeSelf)
        {
            ReiniciarTransform();
            modelo.SetActive(true);
        }
    }

    private void ReiniciarTransform()
    {
        modelo.transform.localPosition = posicionInicial;
        modelo.transform.localRotation = rotacionInicial;
        modelo.transform.localScale = escalaInicial;
    }
}