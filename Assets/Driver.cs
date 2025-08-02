using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 1f; // Speed of steering
    [SerializeField] float moveSpeed = 20f; // Speed of movement
    [SerializeField] float slowSpeed = 15f; // Speed when slowing down
    [SerializeField] float boostSpeed = 30f; // Speed when speeding up

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = slowSpeed; // Slow down when colliding with an object
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "SpeedUp")
        {
            Debug.Log("Speeding up!");
            moveSpeed = boostSpeed; // Increase speed when entering SpeedUp trigger
        }
    }

    // Update is called once per frame
    void Update()
    {
        float steerAmount = Input.GetAxis("Horizontal") * steerSpeed * Time.deltaTime; // Get horizontal input (left/right arrows or A/D keys)
        float moveAmount = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime; // Get vertical input (up/down arrows or W/S keys)
        transform.Rotate(0, 0, -steerAmount); //rotate the object around the Z-axis
        transform.Translate(0, moveAmount, 0); //move the object along the X-axis
    }
}
