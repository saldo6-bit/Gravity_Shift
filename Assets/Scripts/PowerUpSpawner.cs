using UnityEngine;
using System.Collections.Generic;

public class PowerUpSpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> powerUps;

    private void Start()
    {
        RandomizePowerUp();
    }

    public void RandomizePowerUp()
    {
        // Turns off all power-ups
        for (int i = 0; i < powerUps.Count; i++)
        {
            powerUps[i].SetActive(false);
        }

        // 0 = Shield
        // 1 = Speed Boost
        // 2 = Nothing
        int randomIndex = Random.Range(0, 3);

        // Only turn on a power up if 0 or 1 was chosen
        if (randomIndex < powerUps.Count)
        {
            // Turns on the chosen power-up
            powerUps[randomIndex].SetActive(true);
        }
    }
}
