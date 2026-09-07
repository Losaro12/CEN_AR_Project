using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorEscenas : MonoBehaviour
{
    public void CargarEscena(string Modelo3D1)
    {
        SceneManager.LoadScene(Modelo3D1);
    }

}
