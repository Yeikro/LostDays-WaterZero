using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MovimientoArma : MonoBehaviour
{
    public EventReference eventoAudio;
    private EventInstance eventoAudioInstance;

    private float initialHeading;
    private float currentYRotation = 0f;
    public float rotationSpeed = 1f;
    public Disparo disparo;
    public float speed = 300f;
    public float rotacionY;
    public bool recargo = false;

    public void ReproducirAudio()
    {
        // Inicia la reproducción del audio
        eventoAudioInstance.start();
    }

    IEnumerator Start()
    {
        // Habilitar la localización para acceder al compás (magnetómetro)
        Input.location.Start();
        yield return new WaitForSeconds(1);  // Esperar un momento para que el compás se active

        // Activar el giroscopio
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }

        // Obtener la orientación inicial con respecto al norte
        initialHeading = Input.compass.magneticHeading;

        // Crea una instancia del evento de audio
        eventoAudioInstance = RuntimeManager.CreateInstance(eventoAudio);
    }

    void Update()
    {
        rotacionY = Input.acceleration.y;

        if (SystemInfo.supportsGyroscope)
        {
            // Obtener la velocidad angular del giroscopio en el eje Y
            float gyroYRotation = Input.gyro.rotationRateUnbiased.y;

            // Acumular la rotación en el eje Y (de forma incremental)
            currentYRotation -= gyroYRotation * rotationSpeed * Time.deltaTime;

            // Usar el compás (magnetómetro) para obtener la orientación actual con respecto al norte
            float currentHeading = Input.compass.magneticHeading;
            float headingOffset = currentHeading - initialHeading;

            // Aplicar la rotación acumulada junto con el ajuste de orientación
            transform.rotation = Quaternion.Euler(0, currentYRotation + headingOffset, 0);
        }

        if(disparo.cantidadBalas <= 1 && rotacionY > 0.4f)
        {
            ReproducirAudio();
            disparo.cantidadBalas = 10;
            recargo = true;
        }
    }
}
