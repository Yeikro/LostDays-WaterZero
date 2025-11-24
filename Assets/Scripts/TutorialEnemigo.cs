using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialEnemigo : MonoBehaviour
{
    public GameObject[] enemigo;
    public int random;
    public AudioOcclusion parametro_1;
    public int kills;
    public Disparo disparo;
    public PowerUp powerUp;

    private void Update()
    {
        random = Random.Range(0, enemigo.Length);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bala") && powerUp.desactivarEnemigosTutorial == true)
        {
            parametro_1.BucleOff();
            gameObject.SetActive(false);
            enemigo[random].SetActive(true);
            kills++;
            disparo.SumarPuntaje();
        }
        else
        {
            parametro_1.BucleOff();
        }
    }

    private void OnEnable()
    {
        parametro_1.BucleOn();
    }
}
