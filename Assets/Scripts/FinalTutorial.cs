using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;

public class FinalTutorial : MonoBehaviour
{
    public static int puntaje { get; set; } = 0;
    public static int health { get; set; } = 3;

    public int rondaActual;
    public string url = "http://192.168.137.1/LostDaysWaterCero/registro.php?";
    UnityWebRequest www;

    public EventReference audioEvento; // Asigna el evento de FMOD desde el inspector
    private EventInstance eventInstance;
    private float audioDuration; // Duración del audio en segundos

    [SerializeField]
    public int procimaEscena = 2;

    private void Start()
    {
        // Crea la instancia del evento de audio y obtén la descripción
        eventInstance = RuntimeManager.CreateInstance(audioEvento);

        // Obtén la duración del evento de audio
        GetAudioDuration();

        // Inicia el audio
        eventInstance.start();

        // Lanza una coroutine que espera a que el audio termine para cambiar de escena
        StartCoroutine(CheckAudioCompletion());
    }

    private void GetAudioDuration()
    {
        // Obtén la descripción del evento y su duración en milisegundos
        eventInstance.getDescription(out EventDescription eventDescription);
        eventDescription.getLength(out int lengthMs);

        // Convierte la duración a segundos para usar en la coroutine
        audioDuration = lengthMs / 1000f;
    }

    private IEnumerator CheckAudioCompletion()
    {
        // Espera la duración del audio antes de cambiar de escena
        yield return new WaitForSeconds(audioDuration);

        // Cambia a la siguiente escena (reemplaza "NextScene" con el nombre de tu escena)
        if(rondaActual >= 1)
        {
            www = UnityWebRequest.Get(url + "ronda=" + rondaActual + "&vida=" + health + "&puntaje=" + puntaje);
            Debug.Log(url + "ronda=" + rondaActual + "&vida=" + health + "&puntaje=" + puntaje);

            yield return www.SendWebRequest();

            PowerUp.ResetEnemiesDefeated();
            Pierde.ResetVida();
            puntaje = 0;
            health = 3;
            SceneManager.LoadScene(procimaEscena);
        }

        PowerUp.ResetEnemiesDefeated();
        Pierde.ResetVida();
        puntaje = 0;
        health = 3;
        SceneManager.LoadScene(procimaEscena);
    }

    private void OnDestroy()
    {
        // Asegúrate de liberar el evento al destruir el objeto
        eventInstance.release();
    }
}
