using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public WeaponUI UIManager;

    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    public int waveNumber = 1;
    public int enemiesPerWave = 5;

    public float timeBetweenWaves = 5f;

    public GameObject WeaponPanel;

    private int enemiesAlive = 0;

    bool weaponChosen = false;

    void Start()
    {
        StartCoroutine(StartWave());
        
        
    }

    IEnumerator StartWave()
    {

        Debug.Log("Wave " + waveNumber);

        yield return new WaitForSeconds(2f);

        SpawnWave();

        while (enemiesAlive > 0)
        {
            yield return null;
        }

        Debug.Log("Wave Cleared!");

        yield return StartCoroutine(ShowWeaponSelection());

        waveNumber++;
        enemiesPerWave += 2;

        StartCoroutine(StartWave());
    }

    IEnumerator ShowWeaponSelection()
    {
        Time.timeScale = 0f;

        UIManager.GetComponent<WeaponUI>().SetupRandomWeapons();

        // ✅ التعديل الجديد: اختيار الأسلحة قبل تفعيل اللوحة
        WeaponUI uiScript = WeaponPanel.GetComponent<WeaponUI>();
        if (uiScript != null)
        {
            uiScript.SetupRandomWeapons();
        }

        WeaponPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true; // تأكد من إظهار الماوس ليتمكن اللاعب من الضغط

        yield return new WaitUntil(() => weaponChosen == true);

        WeaponPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;

        weaponChosen = false;
    }

    public void WeaponChosen()
    {
        weaponChosen = true;
    }

    void SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);

        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        enemiesAlive--;
    }
}