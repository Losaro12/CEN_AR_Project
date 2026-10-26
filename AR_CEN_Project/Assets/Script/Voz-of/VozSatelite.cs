using UnityEngine;

public class VozSatelite : MonoBehaviour
{
    [SerializeField] private AudioSource voz;
    [SerializeField] private bool reiniciarAlReencontrar = false;

    private bool yaInicio = false;
    private bool estabaReproduciendo = false;

    private void Update()
    {
        // Aplica el volumen de voz configurado en Ajustes en tiempo real,
        // así si lo cambian mientras está hablando, se nota al instante.
        if (ControladorVoz.Instancia != null && voz != null)
            voz.volume = ControladorVoz.Instancia.VolumenVoz;

        // Detecta cuándo la voz empieza/termina para avisarle a la música
        // que se agache o vuelva a su volumen normal.
        bool reproduciendoAhora = voz != null && voz.isPlaying;

        if (reproduciendoAhora != estabaReproduciendo)
        {
            estabaReproduciendo = reproduciendoAhora;

            if (ControladorMusica.Instancia != null)
                ControladorMusica.Instancia.SetDucking(reproduciendoAhora);
        }
    }

    public void OnTargetEncontrado()
    {
        if (reiniciarAlReencontrar)
        {
            voz.Stop();
            voz.Play();
        }
        else if (yaInicio)
        {
            voz.UnPause();
        }
        else
        {
            voz.Play();
            yaInicio = true;
        }
    }

    public void OnTargetPerdido()
    {
        voz.Pause();
    }

    
    /// Detiene la voz y reinicia su estado, para que la próxima vez que se
    /// escanee la tarjeta parta desde el principio. Lo usa el botón Restaurar.
   
    public void Detener()
    {
        voz.Stop();
        yaInicio = false;
    }
}



