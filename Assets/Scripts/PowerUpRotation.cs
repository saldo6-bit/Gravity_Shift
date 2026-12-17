using UnityEngine;

public class PowerUpRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 100f;

    // Update is called once per frame
    void Update()
    {
        RotatePowerUp();
    }

    //
    void RotatePowerUp()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
}
