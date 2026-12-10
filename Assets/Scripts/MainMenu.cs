using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Starts the game
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    // Closes the game
    public void QuitGame()
    {
        Debug.Log("Quit Game");

        Application.Quit();
    }
}
