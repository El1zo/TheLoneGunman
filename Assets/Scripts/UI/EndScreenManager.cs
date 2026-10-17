using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreenManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultText; // Сюда кинем текст

    private void Start()
    {
        // Проверяем, с каким результатом мы сюда пришли
        string result = PlayerPrefs.GetString("GameResult", "Неизвестно");

        if (resultText != null)
        {
            if (result == "Victory")
            {
                resultText.text = "ПОБЕДА!";
                resultText.color = Color.green;
            }
            else if (result == "Defeat")
            {
                resultText.text = "ПОРАЖЕНИЕ";
                resultText.color = Color.red;
            }
        }
    }

    public void RetryMission()
    {
        // Загружаем миссию, из которой пришли
        string lastScene = PlayerPrefs.GetString("LastPlayedScene", "Mission1");
        SceneManager.LoadScene(lastScene);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}