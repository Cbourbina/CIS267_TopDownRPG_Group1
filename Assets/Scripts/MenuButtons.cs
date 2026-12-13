using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public void PlayAgain()
    {
        // unfreeze the game
        Time.timeScale = 1;
        // reload this scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartGame()
    {
        // unfreeze the game in case it was paused
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void GoToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main Menu");
    }

    public void ExitGame()
    {
        // closes the built game
        Application.Quit();
    }
}
