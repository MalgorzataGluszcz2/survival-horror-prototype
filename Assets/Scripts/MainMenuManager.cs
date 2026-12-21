using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void Options()
    { }

    public void Author()
    { }

    public void ExitGame()
    {
        Application.Quit();
    }
}
