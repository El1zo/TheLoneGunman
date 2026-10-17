using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnPhase
    {
        public string name;
        public float startTime;      // В секундах
        public float endTime;        // В секундах
        public float spawnInterval;  // Как часто спавнить
    }

    [Header("Prefabs")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource; // Сюда кинем трек

    [Header("Spawn Settings")]
    public float spawnDistance = 80f;
    public float spawnAngle = 15f;

    [Header("Phases (Фазы)")]
    public SpawnPhase[] phases;

    private float _timer;

    private void Update()
    {
        // Если музыка не играет, ничего не спавним (или ждем)
        if (musicSource == null || !musicSource.isPlaying) return;

        float currentTime = musicSource.time;
        float currentInterval = 3f; // Дефолт, если фаза не найдена

        // Ищем, в какой мы сейчас фазе
        foreach (var phase in phases)
        {
            if (currentTime >= phase.startTime && currentTime < phase.endTime)
            {
                currentInterval = phase.spawnInterval;
                break;
            }
        }

        // Таймер спавна
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            SpawnEnemy();
            _timer = currentInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        float randomAngle = Random.Range(-spawnAngle, spawnAngle);
        Quaternion rotation = Quaternion.Euler(0f, randomAngle, 0f);
        Vector3 spawnDir = rotation * Vector3.forward;
        float randomHeight = Random.Range(-10f, 20f);
        Vector3 spawnPos = transform.position + (spawnDir * spawnDistance) + (Vector3.up * randomHeight);

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        var xrOrigin = FindObjectOfType<Unity.XR.CoreUtils.XROrigin>();
        if (xrOrigin != null && enemy.TryGetComponent<EnemyAI>(out var ai))
        {
            ai.SetTarget(xrOrigin.transform);
        }
    }
}