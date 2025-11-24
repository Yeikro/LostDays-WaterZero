using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarMenu : MonoBehaviour
{
    public float rotacionY;
    public int pasarEscena = 1;

    void Update()
    {
        rotacionY = Input.acceleration.y;

        if(rotacionY > 0.1f )
        {
            SceneManager.LoadScene(pasarEscena);
        }
    }
}
