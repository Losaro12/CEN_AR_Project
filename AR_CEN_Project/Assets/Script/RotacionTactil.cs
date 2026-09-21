using UnityEngine;

public class RotacionTactil : MonoBehaviour
{
    [Header("Sensibilidad del tactil")]
    public float sensibilidad = 5;

    void Update()
    {
        if (Input.GetMouseButton(0)) // se detecta si se mantiene presionado el dedo, o clic(en pcxd)

        {
            float giroHorizontal = Input.GetAxis("Mouse X") * sensibilidad * -1f; //captura solo el movimiento horizontal
            float giroVertical = Input.GetAxis("Mouse Y") * sensibilidad;

            // se rota el objeto solo en eje Y
            transform.Rotate(Vector3.forward, giroHorizontal, Space.Self);

            //rotacion vertical
            transform.Rotate(Vector3.right, giroVertical, Space.Self);
        }
    }
}
