using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdjustSoundBasedOnPosition : MonoBehaviour
{
    public Transform listener; // La referencia al jugador o a la cámara que escucha
    private AudioSource audioSource;
    private AudioLowPassFilter lowPassFilter;

    // Variables para ajustar el filtro
    public float cutoffFrequencyFront = 22000f; // Frecuencia alta cuando está delante
    public float cutoffFrequencyBack = 2000f;  // Frecuencia baja cuando está detrás

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lowPassFilter = GetComponent<AudioLowPassFilter>();

        if (listener == null)
        {
            Debug.LogError("No se ha asignado el listener (jugador o cámara).");
        }
    }

    void Update()
    {
        if (listener != null)
        {
            // Calcular la dirección desde el jugador hacia el objeto de sonido
            Vector3 dirToAudio = (transform.position - listener.position).normalized;

            // Calcular el producto punto entre la dirección del listener y la dirección al sonido
            float dotProduct = Vector3.Dot(listener.forward, dirToAudio);

            // Si el producto punto es negativo, el sonido está detrás
            if (dotProduct < 0)
            {
                // Ajusta la frecuencia de corte para sonidos detrás
                lowPassFilter.cutoffFrequency = cutoffFrequencyBack;
            }
            else
            {
                // Ajusta la frecuencia de corte para sonidos delante
                lowPassFilter.cutoffFrequency = cutoffFrequencyFront;
            }
        }
    }
}
