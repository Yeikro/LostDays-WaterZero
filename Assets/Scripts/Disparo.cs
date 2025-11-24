using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Disparo : MonoBehaviour
{
    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance; // Instancia para manejar el audio

    public GameObject proyectil;
    public float timeDisparo;
    public GameObject puntoDisparo;
    float proximoDisparo;
    public int cantidadBalas = 10;
    public StudioEventEmitter audioDisparo;

    [SerializeField]
    private Button heavyVibrationButton;

    public TutorialEnemigo[] tutorialEnemigo;

    public int totalKills;

    private void Start()
    {
        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
    }

    public void SumarPuntaje()
    {
        totalKills = tutorialEnemigo[0].kills + totalKills + tutorialEnemigo[1].kills + tutorialEnemigo[2].kills + tutorialEnemigo[3].kills;
    }

    public void ReproducirAudio()
    {
        // Inicia la reproducción del audio
        eventoAudioInstance.start();
    }

    public void OnMouseDown()
    {
        if (Time.time > proximoDisparo && cantidadBalas > 1)
        {
            proximoDisparo = Time.time + timeDisparo;
            Disparar();
            cantidadBalas--;
            audioDisparo.enabled = true;
        }
        else
        {
            ReproducirAudio();
            audioDisparo.enabled = false;
        }
    }

    public void Disparar()
    {
        Instantiate(proyectil, puntoDisparo.transform.position, puntoDisparo.transform.rotation);
    }
}
