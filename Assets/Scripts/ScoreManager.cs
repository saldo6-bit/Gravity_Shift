using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private float score;

    // Update is called once per frame
    void Update()
    {
        IncreaseScore();
    }

    //Increases the score based on how long the player stay alive

    void IncreaseScore()
    {
        score += Time.deltaTime;

            scoreText.text = "Score: " + (int)score;
    }
}
