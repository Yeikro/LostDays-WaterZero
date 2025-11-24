using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parametro_1 : MonoBehaviour
{
    private FMOD.Studio.EventInstance instance;

    public FMODUnity.EventReference fmodEvent;

    [SerializeField]
    [Range(0, 1)]
    private int loopUnity;

    void Start()
    {
        instance = FMODUnity.RuntimeManager.CreateInstance(fmodEvent);
        instance.start();
    }

    public void BucleOn()
    {
        loopUnity = 1;
        instance.setParameterByName("Loop", loopUnity);
    }

    public void BucleOff()
    {
        loopUnity = 0;
        instance.setParameterByName("Loop", loopUnity);
    }
}
