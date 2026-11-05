using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Эти методы мы привязаны к кнопкам в меню
    public void StartMission1()
    {
        SceneManager.LoadScene("Mission1");
    }

    public void StartMission2()
    {
        SceneManager.LoadScene("Mission2");
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры");
        Application.Quit();
    }
}