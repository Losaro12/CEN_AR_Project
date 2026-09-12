using System.Collections;
using TMPro;
using UnityEngine;

public class EfectoMaquinaEscribir : MonoBehaviour
{
    [Header("Configuracion del texto")]
    public TMP_Text textoPro;
    public float velocidadLetras = 0.05f; //que tan rapido aparece cada letra

    [Header("Configuracion del sonido")]
    public AudioSource fuenteDeAudio;
    public AudioClip sonidoTecla;



    public void IniciarEfecto()
    {
        if (textoPro != null)
        {
            StopAllCoroutines();
            textoPro.maxVisibleCharacters = 0;
            StartCoroutine(MostrarTextoAnimado());
        }
    }

    public void DetenerEfecto()
    {
        StopAllCoroutines();
        if (textoPro != null) textoPro.maxVisibleCharacters = 0;
    }

    IEnumerator MostrarTextoAnimado()
    {
        yield return new WaitForSeconds(0.1f);
        textoPro.ForceMeshUpdate();
        int totalLetras = textoPro.textInfo.characterCount;

        for (int i = 0; i <= totalLetras; i++)
        {
            textoPro.maxVisibleCharacters = i;
            if (fuenteDeAudio != null && sonidoTecla != null && i > 0 && i <= totalLetras)
            {
                char letraActual = textoPro.textInfo.characterInfo[i - 1].character;
                if (letraActual != ' ' && letraActual != '\n')
                {
                    fuenteDeAudio.pitch = Random.Range(0.95f, 1.05f);
                    fuenteDeAudio.PlayOneShot(sonidoTecla);
                }
            }
            yield return new WaitForSeconds(velocidadLetras);
        }
    }
}
