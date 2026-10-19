using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnPhase
    {
        public string name;
        public float startTime;
        public float endTime;
        public float spawnInterval;
    }

    [Header("Prefabs")]
    [SerializeField] private GameObject[] enemyPrefabs; // Уже массив

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;

    [Header("Spawn Settings")]
    public float spawnDistance = 80f;
    public float spawnAngle = 15f;

    [Header("Enemy Stats (из конфига)")]
    public float enemySpeed = 20f;      // Добавили
    public float enemyFireRate = 3f;    // Добавили
    public float enemyDamage = 10f;     // Добавили

    [Header("Phases (Фазы)")]
    public SpawnPhase[] phases;

    private float _timer;

    private void Update()
    {
        if (musicSource == null || !musicSource.isPlaying) return;

        float currentTime = musicSource.time;
        float currentInterval = 3f;

        foreach (var phase in phases)
        {
            if (currentTime >= phase.startTime && currentTime < phase.endTime)
            {
                currentInterval = phase.spawnInterval;
                break;
            }
        }

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            SpawnEnemy();
            _timer = currentInterval > 0 ? currentInterval : 2f;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        float randomAngle = Random.Range(-spawnAngle, spawnAngle);
        Quaternion rotation = Quaternion.Euler(0f, randomAngle, 0f);
        Vector3 spawnDir = rotation * Vector3.forward;
        float randomHeight = Random.Range(-20f, 20f);
        Vector3 spawnPos = transform.position + (spawnDir * spawnDistance) + (Vector3.up * randomHeight);

        GameObject prefabToSpawn = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        var xrOrigin = FindObjectOfType<Unity.XR.CoreUtils.XROrigin>();
        if (xrOrigin != null && enemy.TryGetComponent<EnemyAI>(out var ai))
        {
            ai.SetTarget(xrOrigin.transform);
            // ПЕРЕДАЕМ НАСТРОЙКИ ИЗ КОНФИГА ВРАГУ
            ai.SetStats(enemySpeed, enemyFireRate, enemyDamage);
        }
    }
}