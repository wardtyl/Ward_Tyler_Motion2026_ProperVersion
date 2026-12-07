using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        idle, move, walk, jump
    }
    private MoveState currentMoveState = MoveState.idle;

    private bool isDashing = false;


    public Rigidbody2D playerRB;
    private float acceleration;
    private float deceleration;
    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;
    public float apexTime;
    public float apexHeight;
    float gravity;
    float initialJumpVelocity;
    private bool wasJumpTriggered = false;

    public float groundCheckDistance;

    public LayerMask groundMask;
    public float dashSpeed;
    public float dashDuration;
    private float timeDashing = 0f;
    private bool dashTriggered;
    private bool chargingPlayer;
    public float chargingTime;
    bool isGrounded;
    public bool isTouching;
    public LayerMask wallMask;
    bool isWallJumping;
    public float wallCheckDistance;

    //This is storing the last direction that the character has been facing
    private FacingDirection lastFacingDirection = FacingDirection.right;
    private Vector2 playerInput;

    // Start is called before the first frame update
    void Start()
    {
        gravity = -2 * apexHeight / (apexTime * apexTime);
        initialJumpVelocity = 2 * apexHeight / apexTime;


        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;
    }

    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.

        MovementUpdate(playerInput);
    }


    // Update is called once per frame
    void Update()
    {
        //walking movement input
        playerInput = new Vector2();
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            playerInput.x -= 1f;
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            playerInput.x += 1f;
        }

        //jumping movement input
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            //prevents double jumping
            if (isGrounded == false)
            {

            }
            else
            {
                wasJumpTriggered = true;
            }
        }

        //dashing movement input
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            chargingPlayer = true;
            dashTriggered = true;
            isDashing = true;

            if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
            {
                chargingPlayer = false;
                //dashTriggered = true;
                //isDashing = true;
            }
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        //Dashing
        Vector2 currentVelocity = playerRB.linearVelocity;
        //dashDuration = chargingTime * dashSpeed;


        if (!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }
        else
        if (dashTriggered)
        {
                //if (chargingPlayer == false)
                //{
                    if (lastFacingDirection == FacingDirection.left)
                    {
                        currentVelocity.x = -dashSpeed;
                    }
                    else
                    {
                        currentVelocity.x = dashSpeed;
                    }
                    dashTriggered = false;
                //}
        }

        timeDashing += Time.deltaTime;
        if (timeDashing > dashDuration)
        {
            isDashing = false;
            timeDashing = 0f;
        }

        //Jumping
        //Apply the gravity that we calculate over time
        currentVelocity.y += gravity * Time.fixedDeltaTime;

        //Rigidbody2D.IsTouching();

        //playerRB.IsTouching();

        //isWallJumping = playerRB.IsTouching(wallMask);

        //isWallJumping = Physics2D.Raycast(transform.position, Vector2.left + Vector2.right, wallCheckDistance, wallMask);

        if (wasJumpTriggered)
        {

            currentVelocity.y = initialJumpVelocity;
            wasJumpTriggered = false;

        }

        playerRB.linearVelocity = currentVelocity;

        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        currentVelocity = WalkUpdate(playerInput, currentVelocity);

        playerRB.linearVelocity = currentVelocity;
    }

    private Vector2 WalkUpdate(Vector2 playerInput, Vector2 currentVelocity)
    {
        //acceleration
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * acceleration * Time.deltaTime;
        }
        else
        {
            //decelerate
            //Player is not pressing keys, so we are decelerating
            float changeInXVelocity = Mathf.Sign(currentVelocity.x) * deceleration * Time.deltaTime;

            //If the change would make the velocity switch directions, then stop
            if (Mathf.Abs(changeInXVelocity) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0f;
            }
            //Else, decelerate as normal
            else
            {
                currentVelocity.x -= changeInXVelocity;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);
        }

        return currentVelocity;
    }

    public bool IsWalking()
    {
        //adds walking animation
        return playerRB.linearVelocity.x != 0;
    }
    public bool IsGrounded()
    {
        //Determines the jumping animation
        //THE ORDER OF THE PARAMETERS MATTERS!!!
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        //What direction the character is facing
        if (playerRB.linearVelocityX > 0.1)
        {
            lastFacingDirection = FacingDirection.right;
        }
        else if (playerRB.linearVelocityX < -0.1)
        {
            lastFacingDirection = FacingDirection.left;
        }

        return lastFacingDirection;
    }
}
