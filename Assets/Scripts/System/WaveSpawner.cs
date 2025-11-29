using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance;

    [Header("Timing Settings")]
    [SerializeField] private float waveDuration = 60f;
    [SerializeField] private float breakTime = 5f;
    [SerializeField] private GameObject[] spawnPoints;

    [Header("Wave Data")]
    public Wave[] waves;
    private int currentWaveIndex = 0;

    private float countdown;
    public bool isBreakTime { get; private set; } = false;
    public bool isGameComplete { get; private set; } = false;

    private List<GameObject> activeEnemies = new List<GameObject>();
    public bool spawnFinished { get; private set; } = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (waves.Length == 0 || spawnPoints.Length == 0) return;
        StartWave();
    }

    private void Update()
    {
        if (isGameComplete) return;

        if (countdown > 0)
        {
            countdown -= Time.deltaTime;
        }

        if (isBreakTime)
        {
            if (countdown <= 0)
            {
                NextWave();
            }
        }
        else
        {
            if (countdown <= 0)
            {
                if (currentWaveIndex >= waves.Length - 1)
                {
                    activeEnemies.RemoveAll(e => e == null);

                    if (spawnFinished && activeEnemies.Count == 0)
                    {
                        FinishGame();
                    }
                }
                else
                {
                    StartBreak();
                }
            }
        }
    }

    private void StartWave()
    {
        isBreakTime = false;
        countdown = waveDuration;
        spawnFinished = false;

        Debug.Log($"Starting Wave {currentWaveIndex + 1}");
        StartCoroutine(SpawnWaveRoutine(currentWaveIndex));
    }

    private void StartBreak()
    {
        isBreakTime = true;
        countdown = breakTime;
        Debug.Log("Break Time!");

        // ClearEnemies(); 
    }

    private void NextWave()
    {
        currentWaveIndex++;
        StartWave();
    }

    private void FinishGame()
    {
        isGameComplete = true;
        Debug.Log("VICTORY!");

        if (GameUI.Instance != null)
        {
            GameUI.Instance.ShowWinScreen();
        }
    }

    private IEnumerator SpawnWaveRoutine(int waveIndex)
    {
        Wave wave = waves[waveIndex];

        for (int i = 0; i < wave.enemies.Length; i++)
        {
            if (isBreakTime) yield break;

            if (wave.enemies[i] == null) continue;

            GameObject randomSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

            GameObject spawnedEnemy = Instantiate(
                wave.enemies[i].gameObject,
                randomSpawn.transform.position,
                randomSpawn.transform.rotation
            );

            activeEnemies.Add(spawnedEnemy);

            yield return new WaitForSeconds(wave.timeToNextEnemy);
        }

        spawnFinished = true;
    }

    private void ClearEnemies()
    {
        foreach (var enemy in activeEnemies) if (enemy != null) Destroy(enemy);
        activeEnemies.Clear();
    }

    public float GetTimeRemaining() => Mathf.Max(0, countdown);
    public int GetCurrentWave() => currentWaveIndex + 1;
    public int GetTotalWaves() => waves.Length;
}

[System.Serializable]
public class Wave
{
    public Enemy[] enemies;
    public float timeToNextEnemy = 1f;
}