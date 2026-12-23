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
    private int currentWaveNumber = 0;
    private bool canSpawn = true;
    private float nextSpawnTime;
    private int _wavesSurvived = 0;
    public int wavesSurvived => _wavesSurvived;
    bool lastWave = false;
    private int enemiesRemainingToSpawn;

    private void Start()
    {
        currentWave = waves[currentWaveNumber];
        enemiesRemainingToSpawn = currentWave.numOfEnemies;
    }

    private void Update()
    {
        if (GameManager.gameOver)
            return;

        lastWave = currentWaveNumber == waves.Length - 1;

        SpawnWave();

        if (canSpawn)
            return;

        GameObject[] totalEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (totalEnemies.Length == 0)
        {
            _wavesSurvived = currentWaveNumber + 1;

            if (!lastWave)
                SpawnNextWave();
            else
                GameManager.GameOver(true);
        }
    }

    private void SpawnNextWave()
    {
        sittingBoss.SetTrigger("Angry");

        currentWaveNumber++;
        currentWave = waves[currentWaveNumber];

        enemiesRemainingToSpawn = currentWave.numOfEnemies;

        nextSpawnTime = Time.time + 1f;
        canSpawn = true;
    }

    private void SpawnWave()
    {
        if (!canSpawn || Time.time < nextSpawnTime)
            return;

        if (enemiesRemainingToSpawn == currentWave.numOfEnemies)
        {
            SoundManager.PlaySound(SoundType.WARHORN);

            if (lastWave)
            {
                sittingBoss.SetBool("lastWave", true);
                GameManager.LastWave();
            }
        }

        GameObject randomEnemy = currentWave.typeOfEnemies[
            Random.Range(0, currentWave.typeOfEnemies.Length)];

        Transform randomPoint = spawnPoints[
            Random.Range(0, spawnPoints.Length)];

        Instantiate(randomEnemy, randomPoint.position, Quaternion.identity);

        enemiesRemainingToSpawn--;
        nextSpawnTime = Time.time + currentWave.spawnInterval;

        if (enemiesRemainingToSpawn <= 0)
            canSpawn = false;
    }
}
