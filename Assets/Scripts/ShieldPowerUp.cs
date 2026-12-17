using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                player.ActivateSheild();

                gameObject.SetActive(false);
            }
        }
    }
}
