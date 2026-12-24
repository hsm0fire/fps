
using UnityEngine;
using System.Collections;
using Unity.Netcode;

public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    public int waveNumber = 1;
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 5f;

    private int enemiesAlive = 0;

    private Coroutine waveRoutine;

    void Start()
    {
        StartWaveLoop();
    }

    void StartWaveLoop()
    {
        if (waveRoutine != null)
            StopCoroutine(waveRoutine);

        waveRoutine = StartCoroutine(WaveLoop());
    }

    IEnumerator WaveLoop()
    {
        while (!NetUtil.IsServer ||
               NetworkManager.Singleton == null ||
               !NetworkManager.Singleton.IsListening)
        {
            yield return null;
        }

        while (true)
        {
            Debug.Log("Wave " + waveNumber);

            yield return new WaitForSeconds(timeBetweenWaves);

            for (int i = 0; i < enemiesPerWave; i++)
                SpawnEnemy();

            yield return new WaitUntil(() => enemiesAlive <= 0);

            Debug.Log("Wave Cleared!");

            waveNumber++;
            enemiesPerWave += 2;
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }

        Transform sp =
            spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject go =
            Instantiate(enemyPrefab, sp.position, sp.rotation);

        NetworkObject networkObject =
            go.GetComponent<NetworkObject>();

        if (networkObject == null)
        {
            Debug.LogError("Enemy prefab has no NetworkObject!");
            Destroy(go);
            return;
        }

        networkObject.Spawn(true);
        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);
    }

    public void ResetMatch()
    {
        if (!NetUtil.IsServer)
            return;

        Debug.Log("Resetting zombie waves...");

        // Stop the old wave coroutine
        if (waveRoutine != null)
        {
            StopCoroutine(waveRoutine);
            waveRoutine = null;
        }

        // Remove all existing zombies
        EnemyAI[] enemies =
            FindObjectsByType<EnemyAI>(FindObjectsSortMode.None);

        foreach (EnemyAI enemy in enemies)
        {
            if (enemy == null)
                continue;

            NetworkObject networkObject =
                enemy.GetComponent<NetworkObject>();

            if (networkObject != null && networkObject.IsSpawned)
            {
                networkObject.Despawn(true);
            }
            else
            {
                Destroy(enemy.gameObject);
            }
        }

        // Reset wave values
        waveNumber = 1;
        enemiesPerWave = 5;
        enemiesAlive = 0;

        // Start a fresh wave loop
        StartWaveLoop();

        Debug.Log("Zombie waves reset successfully!");
    }

    public void WeaponChosen() { }
}
