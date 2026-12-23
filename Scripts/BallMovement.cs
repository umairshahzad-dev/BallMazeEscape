using UnityEngine;

/// <summary>
/// BallMovement.cs
/// 
/// Controls the rolling ball physics movement.
/// Handles keyboard input (WASD and Arrow Keys) and applies force to the Rigidbody.
/// 
/// ATTACH THIS SCRIPT TO: PlayerBall (Sphere GameObject)
/// </summary>
public class BallMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 10f;      // Force applied to ball
    [SerializeField] private float maxSpeed = 15f;       // Maximum ball speed
    [SerializeField] private float groundDrag = 0.5f;    // Drag resistance

    private Rigidbody rb;                                 // Reference to Rigidbody component

    void Start()
    {
        // Get the Rigidbody component attached to this GameObject
        rb = GetComponent<Rigidbody>();

        // Set initial drag for smooth movement
        rb.drag = groundDrag;
    }

    void FixedUpdate()
    {
        // Handle player input
        HandleMovement();

        // Limit maximum speed for gameplay balance
        LimitSpeed();
    }

    void HandleMovement()
    {
        // Get input from keyboard
        float horizontalInput = 0f;
        float verticalInput = 0f;

        // Check for W/A/S/D keys
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            verticalInput = 1f;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            verticalInput = -1f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            horizontalInput = -1f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            horizontalInput = 1f;

        // Create movement direction vector
        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput).normalized;

        // Apply force to Rigidbody if there is input
        if (moveDirection.magnitude > 0)
        {
            rb.AddForce(moveDirection * moveForce, ForceMode.Force);
        }
    }

    void LimitSpeed()
    {
        // Get current velocity
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        // Check if speed exceeds maximum
        if (flatVel.magnitude > maxSpeed)
        {
            // Clamp velocity to maximum speed
            Vector3 limitedVel = flatVel.normalized * maxSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }
}
