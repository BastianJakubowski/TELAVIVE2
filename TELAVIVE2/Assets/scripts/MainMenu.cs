using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("BasicScene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

