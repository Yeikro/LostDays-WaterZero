using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthController : MonoBehaviour
{
    public WaveSpawner salir;
    public int vida = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(vida > 3)
        {

            salir._currentWaveIndex = WaveSpawner.singleton.waves.Length ;
            if (salir._currentWaveIndex >= WaveSpawner.singleton.waves.Length)
            {
                Debug.Log("Perdio");
                return;
            }
        }
    }
}
