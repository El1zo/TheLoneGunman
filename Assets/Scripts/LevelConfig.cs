using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Game/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Time")]
    public float survivalTime = 120f; // Сколько секунд нужно продержаться

    [Header("Spawn")]
    public float spawnAngle = 15f;
    public float spawnDistance = 60f;

    [Header("Difficulty")]
    public float enemySpeed = 15f;
    public float enemyFireRate = 3f;
    public float enemyDamage = 10f;
}