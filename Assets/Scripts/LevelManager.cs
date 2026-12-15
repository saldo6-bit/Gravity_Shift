using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> levelPieces;

    private float nextLevelX = 450f;

    void Start()
    {
        RandomizeLevelOrder();
    }

    // Moves a level piece to the next position
    public void MovePieceToFront(GameObject levelPiece)
    {
        levelPiece.transform.position = new Vector3(
            nextLevelX,
            levelPiece.transform.position.y,
            levelPiece.transform.position.z
        );

        nextLevelX += 100f;
    }

    void RandomizeLevelOrder()
    {
        //Randomizes the list of levels
        for (int i = 0; i < levelPieces.Count; i++)
        {
            int randomIndex = Random.Range(0, levelPieces.Count);

            GameObject temp = levelPieces[i];
            levelPieces[i] = levelPieces[randomIndex];
            levelPieces[randomIndex] = temp;
        }

        // Puts the pieces 100 units apart
        float startX = -50f;

        for (int i = 0; i < levelPieces.Count; i++)
        {
            levelPieces[i].transform.position = new Vector3(
                startX,
                levelPieces[i].transform.position.y,
                levelPieces[i].transform.position.z
            );

            startX += 100f;
        }
    }
}
