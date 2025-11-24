using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance; // Instancia para manejar el audio

    public EventReference eventoAudio2;
    private EventInstance eventoAudioInstance2;

    public GameObject noEstaListo;
    public GameObject proyectil1;
    public GameObject proyectil2;
    public GameObject proyectil3;
    public GameObject proyectil4;
    public float timeDisparo;
    public GameObject puntoDisparo1;
    public GameObject puntoDisparo2;
    public GameObject puntoDisparo3;
    public GameObject puntoDisparo4;
    float proximoDisparo;
    public bool desactivarEnemigosTutorial = true;

    public Disparo disparo;

    public static int EnemiesDefeated { get; private set; } = 0;
    public int totalEnemies;

    [SerializeField]
    private GameObject tutorialFinal;

    public GameObject botones;

    private void Start()
    {
        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
        eventoAudioInstance2 = RuntimeManager.CreateInstance(eventoAudio2);
    }

    private void Update()
    {
        totalEnemies = EnemiesDefeated;

        if(totalEnemies == 5)
        {
            noEstaListo.SetActive(true);
        }
        else
        {
            noEstaListo.SetActive(false);
        }
    }

    public void OnMouseDown()
    {
        Disparo bullets = FindObjectOfType<Disparo>();

        if (Time.time > proximoDisparo && disparo.totalKills > 1 /*&& bullets.cantidadBalas >= 3*/)
        {
            proximoDisparo = Time.time + timeDisparo;
            eventoAudioInstance.start();
            Disparar1();
            Disparar2();
            Disparar3();
            Disparar4();
            desactivarEnemigosTutorial = false;
            tutorialFinal.SetActive(true);
            botones.SetActive(false);
            disparo.totalKills = 0;
        } 
        else if (Time.time > proximoDisparo && totalEnemies >= 5)
        {
            proximoDisparo = Time.time + timeDisparo;
            eventoAudioInstance.start();
            Disparar1();
            Disparar2();
            Disparar3();
            Disparar4();
            EnemiesDefeated = 0;
        }
        else
        {
            eventoAudioInstance2.start();
        }
    }

    public void Disparar1()
    {
        Instantiate(proyectil1, puntoDisparo1.transform.position, puntoDisparo1.transform.rotation);
    }

    public void Disparar2()
    {
        Instantiate(proyectil2, puntoDisparo2.transform.position, puntoDisparo2.transform.rotation);
    }

    public void Disparar3()
    {
        Instantiate(proyectil3, puntoDisparo3.transform.position, puntoDisparo3.transform.rotation);
    }

    public void Disparar4()
    {
        Instantiate(proyectil4, puntoDisparo4.transform.position, puntoDisparo4.transform.rotation);
    }

    public static void IncrementEnemyCounter()
    {
        EnemiesDefeated++;
        Debug.Log("Enemigos derrotados: " + EnemiesDefeated);
    }

    public static void ResetEnemiesDefeated()
    {
        EnemiesDefeated = 0;
    }
}
