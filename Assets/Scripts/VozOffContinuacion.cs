using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VozOffContinuacion : MonoBehaviour
{
    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance;

    public Disparo vozOff3;
    public bool seReproduceAudio = false;

    private void Start()
    {
        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
    }

    public void ReproducirAudio()
    {
        // Inicia la reproducción del audio
        eventoAudioInstance.start();
    }

    private void Update()
    {
        if(vozOff3.cantidadBalas < 0)
        {
            ReproducirAudio();
            seReproduceAudio = true;
        }
    }
}
