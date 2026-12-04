using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform player;

    private float fixedY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Remember the camera starting Y position
        fixedY = transform.position.y;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Follow the player's X position,
        // but keep the camera's Y and Z positions fixed
        transform.position = new Vector3(player.position.x, fixedY, transform.position.z);
    }
}
