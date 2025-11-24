using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class PasarAudio : MonoBehaviour
{
    public List<EventReference> eventosFMOD;  // Lista de referencias a los eventos de FMOD
    private EventInstance instanciaEvento;     // Instancia del evento actual
    private int indiceActual = 0;              // Índice para rastrear el evento actual en la lista
    public AudioOcclusion sonidoGuia;
    public GameObject musicaAmbiente;
    public GameObject botones;
    bool bot = true;

    void Start()
    {
        // Reproduce el primer evento de la lista
        ReproducirEvento(indiceActual);
    }

    void Update()
    {
        // Verificar el estado de reproducción del evento actual
        instanciaEvento.getPlaybackState(out PLAYBACK_STATE estado);

        // Si el evento actual ha terminado
        if (estado == PLAYBACK_STATE.STOPPED)
        {
            // Avanza al siguiente evento
            indiceActual++;
            if (indiceActual < eventosFMOD.Count) // Si hay más eventos en la lista
            {
                ReproducirEvento(indiceActual);
            }
            else
            {
                Debug.Log("Todos los eventos han terminado.");
                // Aquí puedes reiniciar o hacer otra cosa cuando terminen todos los eventos
                sonidoGuia.enabled = true;
                musicaAmbiente.SetActive(true);
                if(bot == true)
                {
                    botones.SetActive(true);
                    bot = false;
                }
            }
        }
    }

    void ReproducirEvento(int indice)
    {
        // Si hay una instancia de evento activa, libérala antes de iniciar el siguiente evento
        if (instanciaEvento.isValid())
        {
            instanciaEvento.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            instanciaEvento.release();
        }

        // Crear una nueva instancia del evento de la lista en el índice dado
        instanciaEvento = RuntimeManager.CreateInstance(eventosFMOD[indice]);
        instanciaEvento.start();
    }

    void OnDestroy()
    {
        // Liberar la instancia actual cuando se destruye el objeto
        if (instanciaEvento.isValid())
        {
            instanciaEvento.release();
        }
    }
}
