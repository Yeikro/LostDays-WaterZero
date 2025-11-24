using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private float _countdown;

    [SerializeField] private GameObject[] _spawnPoints;
    public bool[] disponibilidadRieles;

    public Wave[] waves;

    public int _currentWaveIndex = 0;

    private bool _readyToCount;

    public static WaveSpawner singleton;

    [SerializeField]
    private int _enemyCount = 0;  // Contador de enemigos generados
    [SerializeField]
    private int _maxEnemies = 10;  // Límite de enemigos

    private void Awake()
    {
        singleton = this;
    }

    private void Start()
    {
        _readyToCount = true;
        for (int i = 0; i < waves.Length; i++)
        {
            waves[i]._enemiesLeft = waves[i].enemies.Length;
        }

        disponibilidadRieles = new bool[_spawnPoints.Length];
        for (int i = 0; i < disponibilidadRieles.Length; i++)
        {
            disponibilidadRieles[i] = true;
        }
    }

    private void Update() 
    {
        if(_currentWaveIndex >= waves.Length)
        {
            Debug.Log("Ganaste!");
            return;
        }

        if(_readyToCount == true)
        {
            _countdown -= Time.deltaTime;
        }

        if(_countdown <= 0f)
        {
            _readyToCount = false;
            _countdown = waves[_currentWaveIndex]._timeToNextWave;
            StartCoroutine(SpawnWave());
        }

        if (waves[_currentWaveIndex]._enemiesLeft == 0)
        {
            _readyToCount = true;
            _currentWaveIndex++;
            if (_currentWaveIndex >= waves.Length)
            {
                _currentWaveIndex = waves.Length - 1;
            }
        }    
    }

    private IEnumerator SpawnWave()
    {
        if(_currentWaveIndex < waves.Length)
        {
            for(int i = 0; i < waves[_currentWaveIndex].enemies.Length && _enemyCount < _maxEnemies; i++)
            {
                int rielSelecionado = Random.Range(0, _spawnPoints.Length);

                while (disponibilidadRieles[rielSelecionado] == false)
                {
                    rielSelecionado = Random.Range(0, _spawnPoints.Length);
                    yield return new WaitForSeconds(0.2f);

                }

                EnemyBehaviour enemy = Instantiate(waves[_currentWaveIndex].enemies[i], _spawnPoints[rielSelecionado].transform);
                //enemy.transform.SetParent(_spawnPoints[rielSelecionado].transform);
                enemy.transform.position = _spawnPoints[rielSelecionado].transform.position;
                disponibilidadRieles[rielSelecionado] = false;
                enemy.GetComponent<EnemyBehaviour>().riel = rielSelecionado;

                _enemyCount++;

                yield return new WaitForSeconds(waves[_currentWaveIndex]._timeToNextEnemy);
            }
        }

    }
}

[System.Serializable]

public class Wave
{
    public EnemyBehaviour[] enemies;
    public float _timeToNextEnemy;
    public float _timeToNextWave;
    [HideInInspector] public int _enemiesLeft;


}

