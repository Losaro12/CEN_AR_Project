using UnityEngine;

public class RotacionYSubtitulos : MonoBehaviour
{
    [Header("Sensibilidad de Rotación")]
    public float sensibilidadArrastre = 0.4f;
    public float velocidadAutoRotacion = 15f; // Poner en 0 si no quieres que gire solo al inicio

    [Header("Referencias")]
    public ControlSubtitulos controlSubtitulos;

    private bool estaBloqueado = false;
    private Vector3 posicionInicialClick;
    private Camera camaraPrincipal;

    void Start()
    {
        camaraPrincipal = Camera.main;
    }

    void Update()
    {
        // 1. Rotación automática suave (solo si NO está bloqueado y NO lo estás arrastrando)
        if (!estaBloqueado && !Input.GetMouseButton(0) && velocidadAutoRotacion > 0)
        {
            transform.Rotate(Vector3.up * velocidadAutoRotacion * Time.deltaTime, Space.Self);
        }

        // 2. Guardar posición inicial al presionar la pantalla
        if (Input.GetMouseButtonDown(0))
        {
            posicionInicialClick = Input.mousePosition;
        }

        // 3. Arrastrar el dedo/ratón para GIRAR el satélite libremente
        if (Input.GetMouseButton(0) && !estaBloqueado)
        {
            float rotacionX = Input.GetAxis("Mouse X") * sensibilidadArrastre * 10f;
            float rotacionY = Input.GetAxis("Mouse Y") * sensibilidadArrastre * 10f;

            // Rotación en horizontal (eje Y global) y vertical (eje X global)
            transform.Rotate(Vector3.up, -rotacionX, Space.World);
            transform.Rotate(Vector3.right, rotacionY, Space.World);
        }

        // 4. Detectar TOQUE CORTO para iniciar Audio + Subtítulos
        if (Input.GetMouseButtonUp(0))
        {
            // Si el dedo apenas se movió (menos de 15 píxeles), cuenta como toque/tap
            if (Vector3.Distance(posicionInicialClick, Input.mousePosition) < 15f)
            {
                Ray ray = camaraPrincipal.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    // Verifica si el toque impactó este satélite o a alguno de sus objetos hijos 3D
                    if (hit.transform == transform || hit.transform.IsChildOf(transform))
                    {
                        AlternarAudioYSubtitulos();
                    }
                }
            }
        }
    }

    void AlternarAudioYSubtitulos()
    {
        estaBloqueado = !estaBloqueado;

        if (estaBloqueado)
        {
            // Se detiene la rotación y comienzan audio + texto
            if (controlSubtitulos != null)
            {
                controlSubtitulos.IniciarSubtitulos();
            }
        }
        else
        {
            // Un toque adicional reanuda la rotación y detiene la locución
            if (controlSubtitulos != null)
            {
                controlSubtitulos.DetenerSubtitulos();
            }
        }
    }

    // Método para resetear el satélite cuando la cámara pierde la tarjeta
    public void ReiniciarEstado()
    {
        estaBloqueado = false;
        if (controlSubtitulos != null)
        {
            controlSubtitulos.DetenerSubtitulos();
        }
    }
}
