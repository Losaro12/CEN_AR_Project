using UnityEngine;

public class VozSatelite : MonoBehaviour
{
    [SerializeField] private AudioSource voz;
    [SerializeField] private bool reiniciarAlReencontrar = false;

    private bool yaInicio = false;

    public void OnTargetEncontrado()
    {
        if (reiniciarAlReencontrar)
        {
            voz.Stop();
            voz.Play();
        }
        else if (yaInicio)
        {
            voz.UnPause();   // continúa donde quedó
        }
        else
        {
            voz.Play();      // primera vez que se escanea
            yaInicio = true;
        }
    }

    public void OnTargetPerdido()
    {
        voz.Pause();         // si pierde la tarjeta, se pausa
    }
}