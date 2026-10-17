using UnityEngine;

public class CloudSeaGenerator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject[] cloudPrefabs;
    [SerializeField] private int gridSize = 15;
    [SerializeField] private float spacing = 40f;
    [SerializeField] private float seaHeight = -80f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 40f;     // Скорость полета
    [SerializeField] private float resetDistance = 100f; // На каком расстоянии от игрока телепортировать обратно (по Z)

    private void Start()
    {
        GenerateSea();
    }

    private void GenerateSea()
    {
        if (cloudPrefabs.Length == 0) return;

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                float posX = (x * spacing) - ((gridSize * spacing) / 2f) + Random.Range(-15f, 15f);
                float posZ = (z * spacing) - ((gridSize * spacing) / 2f) + Random.Range(-15f, 15f);
                float posY = seaHeight + Random.Range(-15f, 15f);

                Vector3 spawnPos = new Vector3(posX, posY, posZ);

                GameObject prefabToSpawn = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
                GameObject cloud = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity, transform);

                cloud.transform.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f));
                float randomScale = Random.Range(25f, 45f);
                cloud.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
            }
        }
    }

    private void Update()
    {
        // Вычисляем половину размера поля (20 * 80 / 2 = 800)
        float halfSize = (gridSize * spacing) / 2f;

        foreach (Transform cloud in transform)
        {
            cloud.position += Vector3.forward * moveSpeed * Time.deltaTime;

            // Если облако улетело вперед дальше, чем на 800 метров
            if (cloud.position.z > halfSize)
            {
                // Телепортируем его на противоположный конец поля (на -800)
                cloud.position = new Vector3(cloud.position.x, cloud.position.y, -halfSize);
            }
        }
    }
}