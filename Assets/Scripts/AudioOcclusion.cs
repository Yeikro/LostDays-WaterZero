using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioOcclusion : MonoBehaviour
{
    /*[Header("FMOD Event")]
    [FMODUnity.EventRef]
    public string SelectAudio;
    FMOD.Studio.EventInstance Audio;
    FMOD.Studio.ParameterInstance VolumeParameter;
    FMOD.Studio.ParameterInstance LPFParameter;

    Transform SlLocation;

    [Header("Occlusion Options")]
    [Range(0f, 1f)]
    public float VolumeValue = 0.5f;
    [Range(10f, 22000f)]
    public float LPFCutoff = 10000f;
    public LayerMask OcclusionLayer = 1;

    void Awake()
    {
        SlLocation = GameObject.FindObjectOfType<StudioListener>().transform;
        Audio = FMODUnity.RuntimeManager.CreateInstance(SelectAudio);
        Audio.getParameter("Volume", out VolumeParameter);
        Audio.getParameter("LPF", out LPFParameter);
    }

    void Start()
    {
        FMOD.Studio.PLAYBACK_STATE PbState;
        Audio.getPlaybackState(out PbState);
        if (PbState != FMOD.Studio.PLAYBACK_STATE.PLAYING)
        {
            Audio.start();
        }
    }

    void Update()
    {

        FMODUnity.RuntimeManager.AttachInstanceToGameObject(Audio, GetComponent<Transform>(), GetComponent<Rigidbody>());

        RaycastHit hit;
        Physics.Linecast(transform.position, SlLocation.position, out hit, OcclusionLayer);

        if (hit.collider.name == "Player")
        {
            //Debug.Log ("not occluded");
            NotOccluded();
            Debug.DrawLine(transform.position, SlLocation.position, Color.blue);
        }
        else
        {
            //Debug.Log ("occluded");
            Occluded();
            Debug.DrawLine(transform.position, hit.point, Color.red);
        }
    }

    void Occluded()
    {
        VolumeParameter.setValue(VolumeValue);
        LPFParameter.setValue(LPFCutoff);
    }

    void NotOccluded()
    {
        VolumeParameter.setValue(1f);
        LPFParameter.setValue(22000f);
    }*/

    [Header("FMOD Event")]
    public EventReference SelectAudio; // En vez de usar string, ahora es un EventReference
    FMOD.Studio.EventInstance Audio;

    Transform SlLocation;

    [Header("Occlusion Options")]
    [Range(0f, 1f)]
    public float VolumeValue = 0.5f;
    [Range(10f, 22f)]
    public float LPFCutoff = 10f;
    public LayerMask OcclusionLayer = 1;

    public int loopUnity = 1;

    void Awake()
    {
        SlLocation = GameObject.FindObjectOfType<StudioListener>().transform;
        Audio = FMODUnity.RuntimeManager.CreateInstance(SelectAudio); // Usar EventReference en lugar de string
    }

    void Start()
    {
        FMOD.Studio.PLAYBACK_STATE PbState;
        Audio.getPlaybackState(out PbState);
        if (PbState != FMOD.Studio.PLAYBACK_STATE.PLAYING)
        {
            Audio.start();
        }

        Audio.setParameterByName("Loop", 1);
    }

    void Update()
    {
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(Audio, GetComponent<Transform>(), GetComponent<Rigidbody>());

        RaycastHit hit;
        Physics.Linecast(transform.position, SlLocation.position, out hit, OcclusionLayer);

        if (hit.collider != null && hit.collider.name == "Player")
        {
            Occluded();
            Debug.DrawLine(transform.position, SlLocation.position, Color.blue);
            Debug.Log("si");
        }
        else
        {
            NotOccluded();
            Debug.DrawLine(transform.position, hit.point, Color.red);
            Debug.Log("no");
        }
    }

    void Occluded()
    {
        // Ajustar los parámetros de volumen y LPF
        Audio.setParameterByName("Volume", VolumeValue);
        Audio.setParameterByName("LPF", LPFCutoff);
    }

    void NotOccluded()
    {
        // Restaurar valores cuando no esté ocluido
        Audio.setParameterByName("Volume", 1f);
        Audio.setParameterByName("LPF", 22f);
    }

    void OnDestroy()
    {
        Audio.release(); // Asegurarse de liberar el evento al destruir el objeto
    }

    public void BucleOn()
    {
        loopUnity = 1;
        Audio.setParameterByName("Loop", loopUnity);
        PLAYBACK_STATE playbackState;
        Audio.getPlaybackState(out playbackState);

        if (playbackState != PLAYBACK_STATE.PLAYING)
        {
            Audio.start();
        }
    }

    public void BucleOff()
    {
        loopUnity = 0;
        Audio.setParameterByName("Loop", loopUnity);
        Audio.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }
}
