using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;

    private float score;
    private bool gameOver = false;

    // Update is called once per frame
    void Update()
    {
        if (!gameOver)
        {
            IncreaseScore();
        }
    }

    //Increases the score based on how long the player stay alive
    void IncreaseScore()
    {
        score += Time.deltaTime;

        scoreText.text = "Score: " + (int)score;
    }

    // Stops the score when the game ends
    public void StopScore()
    {
        gameOver = true;

        int finalScore = (int)score;

        // Display the player's final score
        finalScoreText.text = "Final Score: " + finalScore;

        // Get the saved best score
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        // Checks if the player got a new best score
        if (finalScore > bestScore)
        {
            bestScore = finalScore;

            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        // Displays the best score
        bestScoreText.text = "Best Score: " + bestScore;
    }
}
