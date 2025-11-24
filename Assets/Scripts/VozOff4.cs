using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VozOff4 : MonoBehaviour
{
    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance;

    public Disparo disparo;

    private void Start()
    {
        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
    }

    private void Update()
    {
        if (disparo.totalKills > 100)
        {
            ReproducirAudio();
        }
    }

    public void ReproducirAudio()
    {
        // Inicia la reproducción del audio
        eventoAudioInstance.start();
    }
}
