using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    private PlayerPhysics playerPhysics;
    [SerializeField] private PlayerGrab playerGrab;
    [SerializeField] private PlayerAnimation playerAnimation;

    [Header("Data")]
    public Vector2 directionalInput;
    public Vector2 velocity;
    public int direction;
    public bool facingRight;
    public bool levelCompleted;

    [Header("Acceleration and Deceleration")]
    public float maxSpeed;
    private float acceleration;
    public float accelerationTime;
    private float deceleration;
    public float decelerationTime;

    [Header("Jump")]
    public float jumpHeight;
    private float jumpVelocity;
    private bool canJump;
    public bool canJumpInfinite;

    [Header("Grab")]

    public float grabMaxSpeed;
    private float grabAcceleration;
    public float grabAccelerationTime;
    private float grabDeceleration;
    public float grabDecelerationTime;
    public Vector3 grabObjOffset;


    private void Awake()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
        playerGrab = GetComponentInChildren<PlayerGrab>();
        playerAnimation = GetComponentInChildren<PlayerAnimation>();
    }

    private void Start()
    {
        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        grabAcceleration = grabMaxSpeed / grabAccelerationTime;
        grabDeceleration = grabMaxSpeed / grabDecelerationTime;

        jumpVelocity = playerPhysics.GetJumpHeight(jumpHeight);
    }

    private void Update()
    {
        if (playerPhysics.IsGrounded)
        {
            canJump = true;
        }

        if (levelCompleted) 
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);

            playerPhysics.Movement(velocity.x);

            return; 
        }
        
        Vector2 movement = new Vector2();

        if (directionalInput.x > 0)
        {
            movement.x += 1;

            if (!facingRight)
            {
                direction = 1;

                FlipDirection(direction);
            }
        }
        if (directionalInput.x < 0)
        {
            movement.x -= 1;            

            if (facingRight)
            {
                direction = -1;

                FlipDirection(direction);
            }
        }

        MovementUpdate(movement);

        playerPhysics.Movement(velocity.x);
    }
    private void MovementUpdate(Vector2 movement)
    {        
        if (movement.x != 0f)
        {
            velocity.x += movement.x * acceleration * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed, maxSpeed);
        }
        else
        {
            velocity.x = Mathf.MoveTowards( velocity.x, 0, deceleration * Time.deltaTime);
        }       
    }
    public void JumpPressed()
    {
        if (canJump || canJumpInfinite)
        {
            playerAnimation.PlayJumpParticles();
            playerPhysics.Jump(jumpVelocity);

            canJump = false;
        }
    }
    private void FlipDirection(int facingDirection)
    {
        facingRight = !facingRight;

        Vector3 localScale = transform.localScale;

        localScale.x *= -1f;        

        if (playerGrab.grabbedObj && !facingRight)
        {
            playerGrab.grabbedObj.transform.position += (grabObjOffset * localScale.x);
        }
        else if (playerGrab.grabbedObj && facingRight)
        {
            playerGrab.grabbedObj.transform.position += (grabObjOffset * localScale.x);
        }

            transform.localScale = localScale;
    }
}