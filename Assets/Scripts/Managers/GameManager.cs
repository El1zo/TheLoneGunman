using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.XR.CoreUtils;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CabinHealth cabinHealth;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private XROrigin xrOrigin;

    [Header("UI References (Временные)")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Level Config")]
    [SerializeField] private LevelConfig levelConfig;

    [Header("Game Settings")]
    [SerializeField] private float survivalTime = 180f; // Дефолт, если конфиг не привязан

    private float _currentTime;
    private bool _isGameActive = false;

    private void Start()
    {
        // --- ПРИМЕНЯЕМ НАСТРОЙКИ ИЗ КОНФИГА ---
        if (levelConfig != null)
        {
            survivalTime = levelConfig.survivalTime;

            if (enemySpawner != null)
            {
                enemySpawner.spawnAngle = levelConfig.spawnAngle;
                enemySpawner.spawnDistance = levelConfig.spawnDistance;
            }
        }

        // Запускаем игру
        _currentTime = survivalTime;
        _isGameActive = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (enemySpawner != null) enemySpawner.enabled = true;

        if (cabinHealth != null)
            cabinHealth.OnDestroyed.AddListener(GameOver);
    }

    private void Update()
    {
        if (!_isGameActive) return;

        _currentTime -= Time.deltaTime;

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(_currentTime / 60f);
            int seconds = Mathf.FloorToInt(_currentTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        if (_currentTime <= 0f)
        {
            Victory();
        }
    }

    private void GameOver()
    {
        if (!_isGameActive) return;
        _isGameActive = false;

        Debug.Log("[GameManager] ИГРА ОКОНЧЕНА. Вы проиграли.");

        if (enemySpawner != null) enemySpawner.enabled = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (xrOrigin != null) xrOrigin.enabled = false;
    }

    private void Victory()
    {
        if (!_isGameActive) return;
        _isGameActive = false;

        Debug.Log("[GameManager] ПОБЕДА! Вы продержались!");

        if (enemySpawner != null) enemySpawner.enabled = false;

        if (gameOverPanel != null)
        {
            var text = gameOverPanel.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null) text.text = "ПОБЕДА!";
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}