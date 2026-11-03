using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using FutuRIFT; // Добавляем для капсулы

public class EndScreenManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText;

    [Header("Capsule Settings")]
    [SerializeField] private string ip = "127.0.0.1";
    [SerializeField] private int udpPort = 6065;
    [SerializeField] private bool enableCapsule = true;

    private FutuRIFTController _controller;
    private UdpSender _sender;
    private float _currentPitch;
    private float _currentRoll;

    private void Start()
    {
        // 1. Показываем текст
        string result = PlayerPrefs.GetString("GameResult", "Неизвестно");
        if (resultText != null)
        {
            if (result == "Victory") { resultText.text = "ПОБЕДА!"; resultText.color = Color.green; }
            else if (result == "Defeat") { resultText.text = "ПОРАЖЕНИЕ"; resultText.color = Color.red; }
        }

        // 2. Инициализируем капсулу для плавного возврата
        if (enableCapsule)
        {
            _currentPitch = PlayerPrefs.GetFloat("LastPitch", -15f);
            _currentRoll = PlayerPrefs.GetFloat("LastRoll", 0f);

            _sender = new UdpSender(ip, udpPort);
            _controller = new FutuRIFTController(_sender);
            _sender.Connect();
            _controller.Start();
        }
    }

    private void Update()
    {
        if (enableCapsule && _controller != null)
        {
            // Ведем и Pitch, и Roll к 0 (ровное положение)
            _currentPitch = Mathf.Lerp(_currentPitch, 0f, Time.deltaTime * 1.5f);
            _currentRoll = Mathf.Lerp(_currentRoll, 0f, Time.deltaTime * 1.5f);

            // Отправляем без минуса (как ты и сделал ранее)
            _controller.Pitch = _currentPitch;
            _controller.Roll = _currentRoll;
        }
    }

    private void OnDestroy()
    {
        if (_controller != null) _controller.Stop();
        if (_sender != null) _sender.Disconnect();
    }

    public void RetryMission()
    {
        string lastScene = PlayerPrefs.GetString("LastPlayedScene", "Mission1");
        SceneManager.LoadScene(lastScene);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}