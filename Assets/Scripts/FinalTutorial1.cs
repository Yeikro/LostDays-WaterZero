using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalTutorial1 : MonoBehaviour
{
    public EventReference audioEvento; // Asigna el evento de FMOD desde el inspector
    private EventInstance eventInstance;
    private float audioDuration; // Duración del audio en segundos
    public GameObject activarSiguienteAudio;
    public GameObject desactivarbotones;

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
        activarSiguienteAudio.SetActive(true);
        desactivarbotones.SetActive(false);
    }

    public void StopAudio()
    {
        // Detén el audio y libera el evento
        eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        eventInstance.release();
    }

    private void OnDestroy()
    {
        // Asegúrate de liberar el evento al destruir el objeto
        eventInstance.release();
    }
}
