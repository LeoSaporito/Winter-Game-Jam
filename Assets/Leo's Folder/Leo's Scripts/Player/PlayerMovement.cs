using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    private PlayerPhysics playerPhysics;
    [SerializeField] private PlayerGrab playerGrab;

    [Header("Data")]
    public Vector2 directionalInput;
    private float horizontalVelocity;
    public int direction;
    public bool facingRight;

    [Header("Acceleration and Deceleration")]
    public float maxSpeed;
    private float acceleration;
    public float accelerationTime;
    private float deceleration;
    public float decelerationTime;

    [Header("Jump")]
    public float jumpHeight;
    private float jumpVelocity;

    [Header("Grab")]

    public float grabMaxSpeed;
    private float grabAcceleration;
    public float grabAccelerationTime;
    private float grabDeceleration;
    public float grabDecelerationTime;


    private void Awake()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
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
        Vector2 movement = new Vector2();

        if (directionalInput.x > 0)
        {
            movement.x += 1;

            if (!facingRight && !playerGrab.isGrabbing)
            {
                direction = 1;

                FlipDirection(direction);
            }
        }
        if (directionalInput.x < 0)
        {
            movement.x -= 1;            

            if (facingRight && !playerGrab.isGrabbing)
            {
                direction = -1;

                FlipDirection(direction);
            }
        }

        MovementUpdate(movement);

        playerPhysics.Movement(horizontalVelocity);
    }
    private void MovementUpdate(Vector2 movement)
    {
/*        if (isGrabbing)
        {
            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();

            if (movement.x != 0f)
            {
                horizontalVelocity += (movement.x * grabAcceleration * Time.deltaTime);
                horizontalVelocity = Mathf.Clamp(horizontalVelocity, -grabMaxSpeed, grabMaxSpeed);
            }
            else
            {
                horizontalVelocity = Mathf.MoveTowards(horizontalVelocity, 0, (grabDeceleration * Time.deltaTime));
            }
        }
        else 
        {*/
        
        if (movement.x != 0f)
        {
            horizontalVelocity += movement.x * acceleration * Time.deltaTime;
            horizontalVelocity = Mathf.Clamp(horizontalVelocity, -maxSpeed, maxSpeed);
        }
        else
        {
            horizontalVelocity = Mathf.MoveTowards(horizontalVelocity, 0, deceleration * Time.deltaTime);
        }       
    }
    public void JumpPressed()
    {
        playerPhysics.Jump(jumpVelocity);
    }
    public void MoveBox(GameObject grabbedObj)
    {
        PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();

        objPhysicsObject.velocity.x = playerPhysics.velocity.x;

        horizontalVelocity *= objPhysicsObject.friction;
    }
    private void FlipDirection(int facingDirection)
    {
        facingRight = !facingRight;

        Vector3 localScale = transform.localScale;

        localScale.x *= -1f;

        transform.localScale = localScale;
    }
}