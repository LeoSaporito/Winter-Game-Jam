using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    private PhysicsObject physicsObject;
    public GameObject grabHitbox;

    [Header("Data")]
    public Vector2 directionalInput;
    public float horizontalVelocity;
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
    public GameObject grabbedObj;
    public bool isGrabbing;
    public float grabMaxSpeed;
    public float grabAccelerationTime;
    public float grabDecelerationTime;

    public bool canGrab;
    private float grabAcceleration;
    private float grabDeceleration;

    public Vector3 grabCheckOffset;
    public Vector3 grabCheckSize;
    public LayerMask grabLayer;

    private void Awake()
    {
        physicsObject = GetComponent<PhysicsObject>();
    }

    private void Start()
    {
        jumpVelocity = physicsObject.GetJumpHeight(jumpHeight);

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        grabAcceleration = maxSpeed / grabAccelerationTime;
        grabDeceleration = maxSpeed / grabDecelerationTime;

        direction = 1;
        facingRight = true;
    }

    private void Update()
    {
        GrabCheck();
        Grabing();

        Vector2 movement = new Vector2();

        if (directionalInput.x > 0)
        {
            movement.x += 1;

            if (!facingRight && grabbedObj == null)
            {
                direction = 1;
                FlipDirection(direction);
            }
        }
        if (directionalInput.x < 0)
        {
            movement.x -= 1;            

            if (facingRight && grabbedObj == null)
            {
                direction = -1;
                FlipDirection(direction);
            }
        }

        MovementUpdate(movement);
    }
    private void MovementUpdate(Vector2 movement)
    {
        if (canGrab && isGrabbing)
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
        {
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

        physicsObject.Movement(horizontalVelocity);
    }
    public void JumpPressed()
    {
        physicsObject.Jump(jumpVelocity);
    }
    public void GrabCheck()
    {
        canGrab = Physics2D.OverlapBox(transform.position + new Vector3(grabCheckOffset.x * direction, grabCheckOffset.y, grabCheckOffset.z), grabCheckSize, 0, grabLayer);
    }
    public void Grabing()
    {
        if (canGrab && isGrabbing)
        {
            grabbedObj = Physics2D.OverlapBox(transform.position + new Vector3(grabCheckOffset.x * direction, grabCheckOffset.y, grabCheckOffset.z), grabCheckSize, 0, grabLayer).gameObject;

            PhysicsObject objPhysicsObject = grabbedObj.GetComponent<PhysicsObject>();

            objPhysicsObject.velocity.x = physicsObject.velocity.x;
        }
        else
        {
            grabbedObj = null;
        }
    }
    private void FlipDirection(int facingDirection)
    {
        facingRight = !facingRight;

        transform.localScale = new Vector3(transform.localScale.x * facingDirection, transform.localScale.y, transform.localScale.z);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + new Vector3(grabCheckOffset.x * direction, grabCheckOffset.y, grabCheckOffset.z), grabCheckSize);
    }
}