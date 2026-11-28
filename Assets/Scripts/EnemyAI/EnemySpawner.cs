using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy prefabs")]
    public GameObject meleePrefab;
    public GameObject rangedPrefab;
    public GameObject supportPrefab;
    [Range(0f, 1f)] public float rangedChance = 0.3f;     // chance at wave 1
    [Range(0f, 1f)] public float supportChance = 0.15f;   // chance at wave 1

    [Header("Boss")]
    public GameObject bossPrefab;
    public int bossEveryNWaves = 5;

    [Header("Waves")]
    public float firstWaveDelay = 3f;
    public int firstWaveSize = 3;
    public int enemiesAddedPerWave = 2;
    public float timeBetweenWaves = 15f;
    public int maxAliveEnemies = 15;

    [Header("Spawn area (around the player)")]
    public float minSpawnDistance = 12f;
    public float maxSpawnDistance = 20f;

    [Header("Scaling")]
    public ScalingSettings scaling = new ScalingSettings();

    Transform player;
    Experience experience;
    List<GameObject> aliveEnemies = new List<GameObject>();
    int wave = 0;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            experience = p.GetComponent<Experience>();
        }

        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Testing helper: press K to remove all enemies
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            foreach (GameObject e in aliveEnemies)
            {
                if (e != null) Destroy(e);
            }
            aliveEnemies.Clear();
        }

        // Testing helper: press B to spawn a boss right now
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            SpawnBoss();
        }

        // Testing helper: press N to jump 3 waves ahead and see the scaling quickly
        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            wave += 3;
            Debug.Log("Skipped ahead. The next wave will be wave " + (wave + 1));
        }
    }

    // How many "difficulty steps" above the starting point we are right now
    float GetDifficultySteps()
    {
        float waveSteps = Mathf.Max(0, wave - 1);
        float levelSteps = experience != null ? Mathf.Max(0, experience.level - 1) : 0f;
        return Mathf.Lerp(waveSteps, levelSteps, scaling.levelInfluence);
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(firstWaveDelay);

        while (player != null)
        {
            wave++;
            int count = firstWaveSize + (wave - 1) * enemiesAddedPerWave;
            Debug.Log("Wave " + wave + " (" + count + " enemies, difficulty " + GetDifficultySteps().ToString("0.0") + ")");

            if (bossPrefab != null && bossEveryNWaves > 0 && wave % bossEveryNWaves == 0)
            {
                Debug.Log("Boss wave!");
                SpawnBoss();
            }

            for (int i = 0; i < count; i++)
            {
                if (CountAlive() >= maxAliveEnemies) break;

                SpawnOne();
                yield return new WaitForSeconds(0.3f);
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    void SpawnOne()
    {
        Vector3 position;
        if (!TryGetSpawnPoint(out position)) return;

        GameObject prefab = PickPrefab();
        if (prefab == null) return;

        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);

        bool elite = EnemyScaler.Apply(enemy, GetDifficultySteps(), scaling, wave, true);
        if (elite) Debug.Log("An elite spawned!");

        aliveEnemies.Add(enemy);
    }

    void SpawnBoss()
    {
        if (player == null || bossPrefab == null) return;

        Vector3 position;
        if (!TryGetSpawnPoint(out position)) return;

        GameObject boss = Instantiate(bossPrefab, position, Quaternion.identity);

        // Bosses scale like everything else, but are never elites
        EnemyScaler.Apply(boss, GetDifficultySteps(), scaling, wave, false);

        aliveEnemies.Add(boss);
    }

    GameObject PickPrefab()
    {
        // The mix of enemy types shifts a little every wave
        float waveOffset = Mathf.Max(0, wave - 1);
        float support = Mathf.Min(scaling.maxSupportChance, supportChance + scaling.supportChanceGrowth * waveOffset);
        float ranged = Mathf.Min(scaling.maxRangedChance, rangedChance + scaling.rangedChanceGrowth * waveOffset);

        float roll = Random.value;

        if (supportPrefab != null && roll < support) return supportPrefab;
        if (rangedPrefab != null && roll < support + ranged) return rangedPrefab;
        return meleePrefab;
    }

    bool TryGetSpawnPoint(out Vector3 result)
    {
        for (int i = 0; i < 20; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float distance = Random.Range(minSpawnDistance, maxSpawnDistance);

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;
            Vector3 candidate = player.position + offset;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, 5f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

        result = Vector3.zero;
        return false;
    }

    int CountAlive()
    {
        aliveEnemies.RemoveAll(e => e == null);
        return aliveEnemies.Count;
    }
}