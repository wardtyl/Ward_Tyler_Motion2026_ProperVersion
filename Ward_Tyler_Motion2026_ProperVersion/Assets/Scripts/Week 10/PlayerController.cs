using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum VisualState
    {
        idle, move, walk, jump
    }
    private VisualState currentVisualState = VisualState.idle;
    public UnityEvent<VisualState> onVisualStateChange;

    private bool isDashing = false;

    
    public Rigidbody2D playerRB;
    private float acceleration;
    private float deceleration;
    public float accelerationTime;
    public float decelerationTime;
    public float maxSpeed;

    public float apexTime;
    public float apexHeight;
    public float terminalSpeed;

    private float gravity;
    private float initialJumpVelocity;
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

    private bool isTouching;
    public LayerMask wallMask;
    bool isWallJumping;
    public float wallCheckDistance;

    public float coyoteTime;
    private bool isJumping = false;
    private Coroutine coyoteCoroutine;
    bool jumpWasPressed;

    bool isCounting;
    public float timer;
    float maxChargeTime = 3;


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
        if (Keyboard.current.upArrowKey.wasPressedThisFrame &&
            (isGrounded || coyoteCoroutine != null)) //if grounded or coyote time has not been exceeded
        {
            wasJumpTriggered = true;
            if (coyoteCoroutine != null)
            {
                StopCoroutine(coyoteCoroutine);
                coyoteCoroutine = null;
            }
            isJumping = true;
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            jumpWasPressed = true;
        }
        

        //dashing input
        //if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        //{
        //    //timer starts
        //    isCounting = true;
        //}


        //    timer += Time.deltaTime;
        //    if (timer > maxChargeTime)
        //    {
        //        timer = maxChargeTime;
        //    }


        //if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
        //{
        //    dashTriggered = true;
        //    isDashing = true;

        //    isCounting = false;

        //    //timer end
        //}

        //dashing input
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            //timer starts
            isCounting = true;
        }

        if (isCounting && timer < maxChargeTime)
        {
            timer += Time.deltaTime;

        }


        if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
        {
            dashTriggered = true;
            isDashing = true;

            isCounting = false;

            //timer end
        }

        StateUpdate();
    }

    //animations will help with stuff for next year
    private void StateUpdate()
    {
        bool isWalking = IsWalking();
        bool isGrounded = IsGrounded();

        switch (currentVisualState)
        {
            case VisualState.idle:
                //Do stuff because character is idle
                if(isWalking)
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if(isGrounded)
                {
                    currentVisualState = VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;

            case VisualState.walk:
                if(!isWalking)
                {
                    currentVisualState = VisualState.walk;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                if(!isGrounded)
                {
                    currentVisualState |= VisualState.jump;
                    onVisualStateChange.Invoke(currentVisualState);
                }
                break;

            case VisualState.jump:
                if (isGrounded)
                {
                    if (isWalking)
                    {
                        currentVisualState = VisualState.walk;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                    else
                    {
                        currentVisualState = VisualState.idle;
                        onVisualStateChange.Invoke(currentVisualState);
                    }
                }
                break;


        }

        //if (currentVisualState == VisualState.idle)
        //{
        //    //Do stuff because character is idle
        //}
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        //Dashing
        Vector2 currentVelocity = playerRB.linearVelocity;
        


        if (!isDashing)
        {
            currentVelocity = WalkUpdate(playerInput, currentVelocity);
        }
        else
        if (dashTriggered)
        {
                dashSpeed = timer;
                if (chargingPlayer == false)
                {
                    if (lastFacingDirection == FacingDirection.left)
                    {
                        currentVelocity.x = -dashSpeed * timer;
                        timer = 0;
                    }
                    else
                    {
                        currentVelocity.x = dashSpeed * timer;
                        timer = 0;
                    }
                    dashTriggered = false;
                }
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

        //two raycasts one vector left one right, both use ground mask to enable wall jump on both sides

        bool isWallJumpingLeft = Physics2D.Raycast(transform.position, Vector2.left, wallCheckDistance, groundMask);
        bool isWallJumpingRight = Physics2D.Raycast(transform.position, Vector2.right, wallCheckDistance, groundMask);

        if (wasJumpTriggered)
        {
            currentVelocity.y = initialJumpVelocity;
            wasJumpTriggered = false;
            jumpWasPressed = false;
        }
        
        //We are capping the speed at which the player can fall
        //so that it can't go faster than terminal speed 
        //allows the player to get 
        if (!isGrounded || currentVelocity.y > 0)
        {
            if (Mathf.Abs(currentVelocity.y) < -terminalSpeed)
            {
                currentVelocity.y = -terminalSpeed * Mathf.Sign(currentVelocity.y);
            }
        }
        else
        {
                currentVelocity.y = -0.1f;  
        }
        playerRB.linearVelocity = currentVelocity;

        //If we are not dashing, then apply input related stuff as normal (for horizontal motion)
        currentVelocity = WalkUpdate(playerInput, currentVelocity);

        playerRB.linearVelocity = currentVelocity;

        if (isWallJumpingLeft == true)
        {
            if (jumpWasPressed == true) 
                //&& (isGrounded || coyoteCoroutine != null)) //if grounded or coyote time has not been exceeded
            {
                
                wasJumpTriggered = true;
                if (coyoteCoroutine != null)
                {
                    StopCoroutine(coyoteCoroutine);
                    coyoteCoroutine = null;
                }
                isJumping = true;
                jumpWasPressed = false;
            }
        }

        if (isWallJumpingRight)
        {
            if (jumpWasPressed == true) 
                /*&& (isGrounded || coyoteCoroutine != null))*/ //if grounded or coyote time has not been exceeded
            {
                wasJumpTriggered = true;
                if (coyoteCoroutine != null)
                {
                    StopCoroutine(coyoteCoroutine);
                    coyoteCoroutine = null;
                }
                isJumping = true;
                jumpWasPressed = false;
            }
        }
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
        //Determines the jumping animation and coyote time
        //THE ORDER OF THE PARAMETERS MATTERS!!!
        bool areWeGroundedNow = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundMask);
        
        if(isGrounded && !areWeGroundedNow && !isJumping)
        {
            coyoteCoroutine = StartCoroutine(CoyoteTimeUpdate());
        }
       
        if (!isGrounded && areWeGroundedNow)
        {
            isJumping = false;
        }

        isGrounded = areWeGroundedNow;

        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance, Color.red);
        return isGrounded;
    }

    //coroutine will run for coyotetime seconds
    IEnumerator CoyoteTimeUpdate()
    {
        float t = 0;
        while ( t < coyoteTime)
        {
            yield return null;
            t = Time.deltaTime;
        }
        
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
