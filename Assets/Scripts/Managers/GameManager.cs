using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;
public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CabinHealth cabinHealth;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private XROrigin xrOrigin;

    [Header("Level Config")]
    [SerializeField] private LevelConfig levelConfig;

    [Header("Game Settings")]
    [SerializeField] private float survivalTime = 180f;

    [Header("References")]
    [SerializeField] private CapsuleController capsuleController;

    private float _currentTime;
    private bool _isGameActive = false;

    private void Start()
    {
        // Запоминаем, какую миссию мы играем, чтобы потом перезапустить её
        PlayerPrefs.SetString("LastPlayedScene", SceneManager.GetActiveScene().name);

        if (levelConfig != null)
        {
            survivalTime = levelConfig.survivalTime;
            if (enemySpawner != null)
            {
                enemySpawner.spawnAngle = levelConfig.spawnAngle;
                enemySpawner.spawnDistance = levelConfig.spawnDistance;
            }

            enemySpawner.enemySpeed = levelConfig.enemySpeed;
            enemySpawner.enemyFireRate = levelConfig.enemyFireRate;
            enemySpawner.enemyDamage = levelConfig.enemyDamage;
        }

        _currentTime = survivalTime;
        _isGameActive = true;

        if (enemySpawner != null) enemySpawner.enabled = true;


        if (cabinHealth != null)
            cabinHealth.OnDestroyed.AddListener(GameOver);
    }

    private void Update()
    {
        if (!_isGameActive) return;

        _currentTime -= Time.deltaTime;

        if (_currentTime <= 0f)
        {
            Victory();
        }
    }

    private void GameOver()
    {
        if (!_isGameActive) return;
        _isGameActive = false;
        if (enemySpawner != null) enemySpawner.enabled = false;

        if (capsuleController != null)
        {
            PlayerPrefs.SetFloat("LastPitch", capsuleController.GetCurrentPitch());
            PlayerPrefs.SetFloat("LastRoll", capsuleController.GetCurrentRoll());
        }

        if (HapticManager.Instance != null) HapticManager.Instance.StopAllHaptics();
        if (HapticManager.Instance != null) HapticManager.Instance.PlayDefeat();
        
        PlayerPrefs.SetString("GameResult", "Defeat");
        SceneManager.LoadScene("EndScreen");
    }

    private void Victory()
    {
        if (!_isGameActive) return;
        _isGameActive = false;
        if (enemySpawner != null) enemySpawner.enabled = false;

        if (capsuleController != null)
        {
            PlayerPrefs.SetFloat("LastPitch", capsuleController.GetCurrentPitch());
            PlayerPrefs.SetFloat("LastRoll", capsuleController.GetCurrentRoll());
        }
        if (HapticManager.Instance != null) HapticManager.Instance.StopAllHaptics();
        PlayerPrefs.SetString("GameResult", "Victory");
        SceneManager.LoadScene("EndScreen");
    }
    
}