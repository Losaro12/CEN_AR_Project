using UnityEngine;

public class RotacionTactil : MonoBehaviour
{
    [Header("Sensibilidad del tactil")]
    public float sensibilidad = 0.05f;

    private Quaternion rotacionInicial;

    void Start()
    {
        rotacionInicial = transform.localRotation; //empieza la app y esto recuerda la rotacion exacta
    }

    void Update()
    {
        float giroHorizontal = 0f;
        float giroVertical = 0f;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                giroHorizontal = touch.deltaPosition.x * sensibilidad * -1f;
                giroVertical = touch.deltaPosition.y * sensibilidad;
            }
        }

        else if (Input.GetMouseButton(0))
        {
            giroHorizontal = Input.GetAxis("Mouse X") * (sensibilidad * 10f) * -1f; // Ajuste de sensibilidad para PC
            giroVertical = Input.GetAxis("Mouse Y") * (sensibilidad * 10f);
        }

        // Aplicar las rotaciones (Solo si hubo movimiento)
        if (giroHorizontal != 0f || giroVertical != 0f)
        {
            // Se rota el objeto en eje Y (horizontal)
            transform.Rotate(Vector3.forward, giroHorizontal, Space.Self);

            // Rotación vertical
            transform.Rotate(Vector3.right, giroVertical, Space.Self);
        }
    }

    public void RestaurarRotacion()
    {
        transform.localRotation = rotacionInicial;
    }
}
