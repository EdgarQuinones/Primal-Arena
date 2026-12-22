using System.Runtime.CompilerServices;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public string waveName;
    public int numOfEnemies;
    public GameObject[] typeOfEnemies;
    public float spawnInterval;
}

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private Wave[] waves;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Animator sittingBoss;

    private Wave currentWave;
    private int currentWaveNumber;
    private bool canSpawn = true;
    private float nextSpawnTime;
    private int _wavesSurvived = 0;
    public int wavesSurvived => _wavesSurvived;
    bool lastWave = false;

    private void Update()
    {
        lastWave = !((currentWaveNumber + 1) != waves.Length);
        currentWave = waves[currentWaveNumber];
        _wavesSurvived = currentWaveNumber;
        SpawnWave();
        GameObject[] totalEnemies = GameObject.FindGameObjectsWithTag("Enemy"); // Track enemies
        if (totalEnemies.Length == 0)
        {
            if (!canSpawn && !lastWave)
            {
                SpawnNextWave();
            } else
            {
                if (!GameManager.gameOver)
                {
                    GameManager.GameOver(true);
                }
            }

        } 
    }

    private void SpawnNextWave()
    {
        // Boss angry
        sittingBoss.SetTrigger("Angry");
        // horn plays
        SoundManager.PlaySound(SoundType.WARHORN);
        nextSpawnTime++; // Give 1 second spawn dalay for first enemy of everyway
        currentWaveNumber++;
        canSpawn = true;
    }

    private void SpawnWave()
    {
        if (!canSpawn || Time.time < nextSpawnTime)
            return;

        if (lastWave)
        {
            sittingBoss.SetBool("lastWave", true);
            GameManager.LastWave();
        }

        GameObject randomEnemy = currentWave.typeOfEnemies[Random.Range(0, currentWave.typeOfEnemies.Length)];
        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(randomEnemy, randomPoint.position, Quaternion.identity);
        currentWave.numOfEnemies--;
        nextSpawnTime = Time.time + currentWave.spawnInterval;

        if (currentWave.numOfEnemies <= 0)
        {
            canSpawn = false;

        }
        
    }
}
