using UnityEngine;

public class LevelLoop : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float levelLength = 100f;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private PowerUpSpawner powerUpSpawn1;
    [SerializeField] private PowerUpSpawner powerUpSpawn2;
    [SerializeField] private PowerUpSpawner powerUpSpawn3;

    // Update is called once per frame
    void Update()
    {
        CheckPlayerPosition();
    }

    //Checks if this level piece is far behind the player
    void CheckPlayerPosition()
    {
        if (player.position.x > transform.position.x + levelLength)
        {
            MoveLevelPiece();
        }
    }

    //Moves this level piece back in front of the player
    void MoveLevelPiece()
    {
        // Moves this level piece back in front
        levelManager.MovePieceToFront(gameObject);

        // Randomizes the power-ups again
        if (powerUpSpawn1 != null)
        {
            powerUpSpawn1.RandomizePowerUp();
        }

        if (powerUpSpawn2 != null)
        {
            powerUpSpawn2.RandomizePowerUp();
        }

        if (powerUpSpawn3 != null)
        {
            powerUpSpawn3.RandomizePowerUp();
        }
    }
}
