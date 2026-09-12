using UnityEngine;

public class ControladorMusica : MonoBehaviour
{
    private static ControladorMusica instance;

    private void Awake()
    {
        if (instance == null)
        {
            // evita a que se duplique
            instance = this;
            DontDestroyOnLoad(gameObject);  //hace que el objeto sobreviva al cambio de escena
        }

        else
        {
            Destroy(gameObject); //destruye el duplicado
        }

    }
}
