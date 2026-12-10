using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    // Shows the Game Over screen
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    // Restarts the current game
    public void RetryButton()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(currentScene);
    }

    // Quits the current game
    public void QuitButton()
    {
        Debug.Log("Quit Game");

        Application.Quit();
    }
}
