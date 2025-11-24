using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour

{
    /*// Start is called before the first frame update
    protected float _enemyLocation;
    public float distance = 2f;
    public float speed = 0.2f;
    private WaveSpawner _waveSpawner;
    public int riel;

    void Start()
    {
        _waveSpawner = GetComponentInParent<WaveSpawner>();
        transform.forward = (PlayerController.singleton.transform.position - transform.position).normalized;
        //_enemyLocation = -13f;
        StartCoroutine(Teleport());
    }

    // Update is called once per frame
    void Update()
    {
    //gameObject.transform.position = new Vector3(_enemyLocation, 0.43f, 0f);
    }

    private void OnTriggerEnter()
    {
        if (PlayerController.singleton.GetComponent<Rigidbody>())
        {
            Debug.Log("Me pegan");
            Destroy(gameObject);
            _waveSpawner.waves[_waveSpawner._currentWaveIndex]._enemiesLeft--;
        }
    }

    private void OnDestroy()
    {
        WaveSpawner.singleton.disponibilidadRieles[riel] = true;
    }

    private IEnumerator Teleport()
    {
        while ((PlayerController.singleton.transform.position - transform.position).magnitude > distance)
        {
            yield return new WaitForSeconds(0.1f);

            //gameObject.transform.position = new Vector3(_enemyLocation, 0.48f, 0f);
            //_enemyLocation = _enemyLocation + 3f;
            transform.Translate(0, 0, speed);
        }
    }*/

    public float triggerDistance = 0.5f; // Distancia mínima para detenerse cerca del jugador
    public float teleportInterval = 0.5f; // Tiempo entre cada teletransporte
    public float teleportStep = 2f; // Tamaño del salto de teletransporte
    private WaveSpawner _waveSpawner;
    public int riel;

    public AudioOcclusion parametro_1;


    void Start()
    {
        _waveSpawner = GetComponentInParent<WaveSpawner>();
        StartCoroutine(TeleportTowardsPlayer());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            FinalTutorial.health--;
            Pierde.RecibeDano();
            parametro_1.BucleOff();
            Debug.Log("Me pegan");
            Destroy(gameObject);
            _waveSpawner.waves[_waveSpawner._currentWaveIndex]._enemiesLeft--;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bala"))
        {
            FinalTutorial.puntaje++;
            PowerUp.IncrementEnemyCounter();
            parametro_1.BucleOff();
            Destroy(gameObject);
            _waveSpawner.waves[_waveSpawner._currentWaveIndex]._enemiesLeft--;
        }
    }

    private void OnDestroy()
    {
        WaveSpawner.singleton.disponibilidadRieles[riel] = true;
    }

    private IEnumerator TeleportTowardsPlayer()
    {
        while ((PlayerController.singleton.transform.position - transform.position).magnitude > triggerDistance)
        {
            Vector3 direction = (PlayerController.singleton.transform.position - transform.position).normalized;

            // Reduce el salto conforme el enemigo se acerca al jugador para asegurar colisión
            float currentStep = Mathf.Min(teleportStep, (PlayerController.singleton.transform.position - transform.position).magnitude - triggerDistance);
            transform.position += direction * currentStep;

            yield return new WaitForSeconds(teleportInterval);
        }
    }
}
