using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravityStrength = 3f;
    [SerializeField] private float gravityCooldown = 3f;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private float boostSpeed = 8f;
    [SerializeField] private float boostTime = 3f;
    [SerializeField] private GameObject shieldVisual;

    private Rigidbody2D rb;
    private bool gravityDown = true;
    private bool canChangeGraity = true;
    private bool hasShield = false;
    private bool isInvincible = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityStrength;
    }

    void Update()
    {
        // Checks for the Space bar on computer
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        //Checks for the screen been touch on mobile
        bool screenTouched = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;

        //Checks if the player pressed the space bar this frame 
        if ((spacePressed || screenTouched) && canChangeGraity)
        {
            ShiftGravity();
            StartCoroutine(GravityCooldown());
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

    // Prevents the player from shifting gravity again
    // until the cooldown finishes
    IEnumerator GravityCooldown()
    {
        canChangeGraity = false;

        yield return new WaitForSeconds(gravityCooldown);

        canChangeGraity = true;
    }

    //Called when the player dies
    public void Die()
    {
        // Don't take damage while temporarily invincible
        if (isInvincible)
        {
            return;
        }

        // Uses the shield instead of player dying
        if (hasShield)
        {
            hasShield = false;

            shieldVisual.SetActive(false);

            StartCoroutine(ShieldProtection());

            return;
        }

        //Stops the player score
        scoreManager.StopScore();

        //Shows the Game Over scene
        gameOverPanel.SetActive(true);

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

    public void SpeedBoost()
    {
        StartCoroutine(SpeedBoostCoroutine());
    }

    IEnumerator SpeedBoostCoroutine()
    {
        float normalSpeed = moveSpeed;

        // Makes player faster
        moveSpeed = boostSpeed;

        // Keeps boost active for a few seconds
        yield return new WaitForSeconds(boostTime);

        // Returns to normal speed
        moveSpeed = normalSpeed;
    }

    public void ActivateSheild()
    {
        hasShield = true;

        shieldVisual.SetActive(true);
    }

    IEnumerator ShieldProtection()
    {
        isInvincible = true;

        yield return new WaitForSeconds(1f);

        isInvincible = false;
    }

    public bool UseShield()
    {
        if (hasShield)
        {
            hasShield = false;

            shieldVisual.SetActive(false);

            StartCoroutine(ShieldProtection());

            return true;
        }

        return false;
    }
}
