using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravityStrength = 3f;
    [SerializeField] private float gravityCooldown = 3f;
    [SerializeField] private GameObject gameOverText;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject restartButton;

    private Rigidbody2D rb;
    private bool gravityDown = true;
    private bool canChangeGraity = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityStrength;
    }

    void Update()
    {
        //Checks if the player pressed the space bar this frame 
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ShiftGravity();
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    // Moves the player automatically to the right
    void MovePlayer()
    {
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }

    // Changes gravity between down and up
    void ShiftGravity()
    {
        gravityDown = !gravityDown;

        if (gravityDown)
        {
            rb.gravityScale = gravityStrength;
        }
        else
        {
            rb.gravityScale = -gravityStrength;
        }
    }
    //Called when the player dies
    public void Die()
    {
        //Stops the player score
        scoreManager.StopScore();

        //Shows the Game Over scene
        gameOverText.SetActive(true);

        //Hides the player
        gameObject.SetActive(false);

        //Shows the Restart button
        gameObject.SetActive(false);

    }

    // Restarts the current level
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
