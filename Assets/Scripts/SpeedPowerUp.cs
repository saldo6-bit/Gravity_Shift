using UnityEngine;

public class SpeedPowerUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                player.SpeedBoost();

                gameObject.SetActive(false);
            }
        }
    }
}
