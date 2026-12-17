using UnityEngine;

public class LaserMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float speedIncrease = 0.1f;
    [SerializeField] private float maxSpeed = 10f;

    // Update is called once per frame
    void Update()
    {
        MoveLaser();
        IncreaseSpeed();
    }

    // Moves the laser continuously to the right
    void MoveLaser()
    {
        transform.position += Vector3.right * moveSpeed * Time.deltaTime;
    }

    // Checks if the laser touches the player
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                bool shieldWasUsed = player.UseShield();

                if (shieldWasUsed)
                {
                    PushBack();
                }
                else
                {
                    player.Die();
                }
            }
        }
    }

    //Slowly increases the laser's speed
    void IncreaseSpeed()
    {
        if (moveSpeed < maxSpeed)
        {
            moveSpeed += speedIncrease * Time.deltaTime;
        }
    }

    public void PushBack()
    {
        transform.position += Vector3.left * 5f;
    }
}
