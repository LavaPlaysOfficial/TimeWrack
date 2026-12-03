using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

// This script handles player movement, including walking, sprinting, crouching, jumping, dashing 
// and place for other movement based mechanics in the furute.

// Comment language: English (for simplicity)
// Might change to Hungarian(?)

// Future plans all around and on the to-do list aswell.
// Might migrate to Jira.

[RequireComponent(typeof(CharacterController))]
public class playerMove : MonoBehaviour
{
    //--Variables for Movement--//
    [Header("Movement")]
    public float sprintPower = 2.1f;
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -20f;
    public float crouchSpeed = 0.5f;
    //--Controls/Keybinds--//
    [Header("Controls")]
    public Key moveForwardKey = Key.W;
    public Key moveBackwardKey = Key.S;
    public Key moveLeftKey = Key.A;
    public Key moveRightKey = Key.D;
    public Key jumpKey = Key.Space;
    public Key sprintKey = Key.LeftShift;
    public Key crouchKey = Key.LeftCtrl;
    public Key dashKey = Key.Q;
    //--Private Variables--//
    private float baseMoveSpeed;
    private Vector3 velocity;
    private CharacterController controller;
    //--Logic starts here--//
    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        baseMoveSpeed = moveSpeed;
    }
    //--Movement Logic--//
    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        float h = 0f; // Variable for horizontal movement
        if (Keyboard.current[moveRightKey].isPressed) 
        // moveRightKey is most probably D, check if it is pressed, if yes, then add 1 to h
        {
            h += 1f;
        }
        if (Keyboard.current[moveLeftKey].isPressed) 
        // moveLeftKey is most probably A, check if it is pressed, if yes, then subtract 1 from h
        {
            h -= 1f;
        }

        float v = 0f; // Variable for vertical movement
        if (Keyboard.current[moveForwardKey].isPressed) 
        // moveForwardKey is most probably W, check if it is pressed, if yes, then add 1 to v
        {
            v += 1f;
        }
        if (Keyboard.current[moveBackwardKey].isPressed) 
        // moveBackwardKey is most probably S, check if it is pressed, if yes, then subtract 1 from v
        {
            v -= 1f;
        }

        // Get the camera's forward and right vectors
        Transform cam = Camera.main.transform;
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Calculate the movement direction based on input and camera orientation
        Vector3 move = camRight * h + camForward * v;

        if (controller.isGrounded && velocity.y < 0)
        // Gravity logic to pull down if velocity.y is negative (falling)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        // Apply gravity to the vertical velocity

        if (Keyboard.current[jumpKey].wasPressedThisFrame && controller.isGrounded)
        // Jump logic, jumpKey is most probaly Space, and if grounded, then apply jumpForce to velocity.y
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            v += 5f;
        }

        if (Keyboard.current[sprintKey].isPressed && Keyboard.current[crouchKey].isPressed)
        //Sprint and Crouch logic, if both are pressed, then apply sprintPower and crouchSpeed to moveSpeed...
        {
            moveSpeed = baseMoveSpeed * sprintPower * crouchSpeed;
        }
        else
        //...if only one of them is pressed, then apply the respective speed to moveSpeed
        {
            if (Keyboard.current[sprintKey].isPressed)
            {
                moveSpeed = baseMoveSpeed * sprintPower;
            }

            if (Keyboard.current[crouchKey].isPressed)
            {
                moveSpeed = baseMoveSpeed * crouchSpeed;
            }
        }

        if (Keyboard.current[crouchKey].wasReleasedThisFrame)
        // Reset moveSpeed to baseMoveSpeed when crouchKey is released
        {
            moveSpeed = baseMoveSpeed;
        }

        if (Keyboard.current[sprintKey].wasReleasedThisFrame)
        // Reset moveSpeed to baseMoveSpeed when sprintKey is released
        {
            moveSpeed = baseMoveSpeed;
        }

        if (Keyboard.current[dashKey].wasPressedThisFrame)
        // Apply dash logic when dashKey is pressed
        {
            StartCoroutine(Dash());
        }

        // Calculate the final movement vector and apply it to the CharacterController
        Vector3 finalMove = (move * moveSpeed) + new Vector3(0, velocity.y, 0);
        controller.Move(finalMove * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        // Rotate the player to face the movement direction if there is significant movement
        {
            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }
    }

    IEnumerator Dash()
    // Coroutine to handle dash logic
    {
        moveSpeed = baseMoveSpeed * sprintPower * 2f; // Increase moveSpeed for dash
        yield return new WaitForSeconds(0.15f); // Dash length (seconds)
        moveSpeed = baseMoveSpeed; //then reset moveSpeed to baseMoveSpeed

        // PS.: Implement dash cooldown/stamina system in the future
        // Implement side-dash, dodge and other stamina-based mechanics in the future
    }
}