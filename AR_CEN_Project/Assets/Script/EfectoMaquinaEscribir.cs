using System.Collections;
using TMPro;
using UnityEngine;

public class EfectoMaquinaEscribir : MonoBehaviour
{
    [Header("Configuracion del texto")]
    public TMP_Text textoPro;
    public float velocidadLetras = 0.03f; //que tan rapido aparece cada letra

    [Header("Configuracion del sonido")]
    public AudioSource fuenteDeAudio;
    public AudioClip sonidoTecla;



    private void OnEnable()
    {
        //onenable se asegura que el efecto se reprofuzca cada que la camara detecta la tarjeta y encienda el modelo
        if(textoPro != null)
        {
            StartCoroutine(MostrarTextoAnimado());
        }
    }

    IEnumerator MostrarTextoAnimado()
    {
        // se fuerza a unity a procesar el texto antes de animarlo
        textoPro.ForceMeshUpdate();
        int totalLetras = textoPro.textInfo.characterCount;

        //se esconde las letras al inicio
        textoPro.maxVisibleCharacters = 0;

        //se hacen visible una letra a la vez
        for (int i = 0; i <= totalLetras; i++)
        {
            textoPro.maxVisibleCharacters = i;
            if (fuenteDeAudio != null && sonidoTecla != null && i > 0)
            {
                char letraActual = textoPro.textInfo.characterInfo[i - 1].character;
                if (letraActual != ' ')
                {
                    fuenteDeAudio.PlayOneShot(sonidoTecla);
                }

            }
            yield return new WaitForSeconds(velocidadLetras); //pausa entre letras
        }
    }
}
