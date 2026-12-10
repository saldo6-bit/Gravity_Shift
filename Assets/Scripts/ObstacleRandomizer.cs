using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class ObstacleRandomizer : MonoBehaviour
{
    [SerializeField] private List<GameObject> obstaclePatterns;

    //
    public void RandomizePattern()
    {
        //
        foreach(GameObject pattern in obstaclePatterns)
        {
            pattern.SetActive(false);
        }

        //
        int randomPattern = Random.Range(0, obstaclePatterns.Count);

        //
        obstaclePatterns[randomPattern].SetActive(true);
    }
}
