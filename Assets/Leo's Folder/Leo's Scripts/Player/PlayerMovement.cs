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
    }

    private void Update()
    {
        Vector2 movement = new Vector2();

        if (directionalInput.x > 0)
        {
            movement.x += 1;
        }
        if (directionalInput.x < 0)
        {
            movement.x -= 1;
        }

        GrabCheck();

        MovementUpdate(movement);
    }
    private void MovementUpdate(Vector2 movement)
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

        physicsObject.Movement(horizontalVelocity);
    }
    public void JumpPressed()
    {
        physicsObject.Jump(jumpVelocity);
    }
    public void GrabCheck()
    {
        canGrab = Physics2D.OverlapBox(transform.position + grabCheckOffset, grabCheckSize, 0, grabLayer);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + grabCheckOffset, grabCheckSize);
    }
}