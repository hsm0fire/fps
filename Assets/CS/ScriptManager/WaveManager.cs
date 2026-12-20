using UnityEngine;
using System.Collections;
using Unity.Netcode;

public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;   // لازم يحتوي NetworkObject
    public Transform[] spawnPoints;

    public int waveNumber = 1;
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 5f;

    private int enemiesAlive = 0;

    void Start()
    {
        StartCoroutine(WaveLoop());
    }

    IEnumerator WaveLoop()
    {
        // ننتظر حتى يبدأ الـ Host اللعبة (الزومبي يُنشأ من السيرفر فقط)
        while (!NetUtil.IsServer || !NetworkManager.Singleton.IsListening)
            yield return null;

        while (true)
        {
            Debug.Log("Wave " + waveNumber);
            yield return new WaitForSeconds(timeBetweenWaves);

            for (int i = 0; i < enemiesPerWave; i++) SpawnEnemy();
            yield return new WaitUntil(() => enemiesAlive <= 0);

            Debug.Log("Wave Cleared!");
            waveNumber++;
            enemiesPerWave += 2;
        }
    }

    void SpawnEnemy()
    {
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject go = Instantiate(enemyPrefab, sp.position, sp.rotation);
        go.GetComponent<NetworkObject>().Spawn(true);
        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        enemiesAlive--;
    }

    public void WeaponChosen() { }
}
