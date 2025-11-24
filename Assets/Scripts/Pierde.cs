using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pierde : MonoBehaviour
{
    public static int vida { get; private set; } = 0;
    public GameObject botones;
    public GameObject siguienteAudio;
    public GameObject Enemigos;

    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance;

    public FinalTutorial1 finalTutorial;

    private void Start()
    {
        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
    }

    private void Update()
    {
        if(vida == 1)
        {
            eventoAudioInstance.start();
        }

        if(vida == 3)
        {
            botones.SetActive(false);
            siguienteAudio.SetActive(true);
            finalTutorial.StopAudio();
            vida = 0;
            PowerUp.ResetEnemiesDefeated();

            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
            foreach (GameObject enemigo in enemigos)
            {
                AudioOcclusion audioOcclusion = enemigo.GetComponent<AudioOcclusion>();
                if (audioOcclusion != null)
                {
                    audioOcclusion.BucleOff();
                }
            }

            Enemigos.SetActive(false);
        }
    }

    public static void RecibeDano()
    {
        vida++;
        Debug.Log("Vida: " + vida);
    }

    public static void ResetVida()
    {
        vida = 0;
    }
}
