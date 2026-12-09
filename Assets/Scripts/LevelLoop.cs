using UnityEngine;

public class LevelLoop : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float levelLength = 100f;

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
        transform.position += Vector3.right * levelLength * 3;
    }
}
