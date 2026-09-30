using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControlSubtitulos : MonoBehaviour
{
    public enum TipoEfecto { DesvanecimientoSuave, MaquinaDeEscribir }

    [System.Serializable]
    public class LineaSubtitulo
    {
        [TextArea(2, 3)]
        public string frase;
        public float duracionSegundos = 3f;
    }

    [Header("Componentes")]
    public TMP_Text textoPantalla;
    public AudioSource audioLocucion;
    public GameObject panelFondo;

    [Header("Configuración de Efecto Visual")]
    public TipoEfecto efectoAlAparecer = TipoEfecto.DesvanecimientoSuave;
    [Tooltip("Velocidad del fade o de escritura (en segundos)")]
    public float duracionEfecto = 0.35f;

    [Header("Guion de Subtítulos")]
    public List<LineaSubtitulo> guion = new List<LineaSubtitulo>();

    public void IniciarSubtitulos()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();

        if (panelFondo != null) panelFondo.SetActive(true);

        if (audioLocucion != null)
        {
            audioLocucion.Stop();
            audioLocucion.Play();
        }

        StartCoroutine(SecuenciaSubtitulos());
    }

    public void DetenerSubtitulos()
    {
        StopAllCoroutines();

        if (audioLocucion != null)
        {
            audioLocucion.Stop();
        }

        if (textoPantalla != null)
        {
            textoPantalla.text = "";
            textoPantalla.alpha = 1f;
            textoPantalla.maxVisibleCharacters = 99999;
        }

        if (panelFondo != null) panelFondo.SetActive(false);
    }

    IEnumerator SecuenciaSubtitulos()
    {
        foreach (LineaSubtitulo linea in guion)
        {
            if (textoPantalla != null)
            {
                if (efectoAlAparecer == TipoEfecto.DesvanecimientoSuave)
                {
                    yield return StartCoroutine(MostrarConFade(linea));
                }
                else if (efectoAlAparecer == TipoEfecto.MaquinaDeEscribir)
                {
                    yield return StartCoroutine(MostrarConMaquina(linea));
                }
            }
        }

        // Limpiar al terminar el audio
        if (textoPantalla != null) textoPantalla.text = "";
        if (panelFondo != null) panelFondo.SetActive(false);
    }

    // --- EFECTO 1: FADE IN / FADE OUT ---
    IEnumerator MostrarConFade(LineaSubtitulo linea)
    {
        textoPantalla.maxVisibleCharacters = 99999;
        textoPantalla.text = linea.frase;

        // 1. Aparecer suavemente (Fade In)
        float tiempoFade = Mathf.Min(duracionEfecto, linea.duracionSegundos * 0.25f);
        float t = 0f;
        while (t < tiempoFade)
        {
            t += Time.deltaTime;
            textoPantalla.alpha = Mathf.Lerp(0f, 1f, t / tiempoFade);
            yield return null;
        }
        textoPantalla.alpha = 1f;

        // 2. Mantener el texto legible (descontando el tiempo de los fades para no perder sincronía con la voz)
        float tiempoEspera = Mathf.Max(0f, linea.duracionSegundos - (tiempoFade * 2f));
        yield return new WaitForSeconds(tiempoEspera);

        // 3. Desaparecer suavemente (Fade Out)
        t = 0f;
        while (t < tiempoFade)
        {
            t += Time.deltaTime;
            textoPantalla.alpha = Mathf.Lerp(1f, 0f, t / tiempoFade);
            yield return null;
        }
        textoPantalla.alpha = 0f;
    }

    // --- EFECTO 2: MÁQUINA DE ESCRIBIR RÁPIDA ---
    IEnumerator MostrarConMaquina(LineaSubtitulo linea)
    {
        textoPantalla.alpha = 1f;
        textoPantalla.text = linea.frase;
        textoPantalla.maxVisibleCharacters = 0;
        textoPantalla.ForceMeshUpdate();

        int totalLetras = textoPantalla.textInfo.characterCount;
        // Calcula el tiempo de escritura para que no supere el tiempo total de la frase
        float tiempoEscritura = Mathf.Min(duracionEfecto * 2f, linea.duracionSegundos * 0.5f);
        float velocidadPorLetra = totalLetras > 0 ? tiempoEscritura / totalLetras : 0.02f;

        float tiempoTranscurrido = 0f;
        for (int i = 0; i <= totalLetras; i++)
        {
            textoPantalla.maxVisibleCharacters = i;
            yield return new WaitForSeconds(velocidadPorLetra);
            tiempoTranscurrido += velocidadPorLetra;
        }

        // Espera el resto del tiempo de la frase para mantener la sincronía con el audio
        float tiempoRestante = Mathf.Max(0f, linea.duracionSegundos - tiempoTranscurrido);
        yield return new WaitForSeconds(tiempoRestante);
    }
}