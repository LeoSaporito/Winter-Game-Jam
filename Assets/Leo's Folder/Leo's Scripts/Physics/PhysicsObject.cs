using System;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Data")]
    public Vector2 velocity;
    private Rigidbody2D rb;
    public bool isGrabbed;

    [Header("Gravity")]
    private float gravity;
    public float apexHeight;
    public float apexTime;
    private float terminalVelocity;

    [Header("Grounded Check")]
    public bool isGrounded;
    public LayerMask groundedLayer;

    [Header("Friction")]
    public float friction;
    private float deceleration;
    public float decelerationTime;
    public float maxSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        terminalVelocity = gravity * apexTime;

        deceleration = maxSpeed / decelerationTime;
    }

    public void SimulateUpdate()
    {
        if (!isGrabbed && velocity.x != 0)
        {
            Friction();
        }
    }
    public void Movement(float movement)
    {
        velocity.x = movement;
    }
    public void Friction()
    {
        velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
    }

    public void SimulateFixedUpdate()
    {
        Gravity();

        rb.linearVelocity = velocity;
    }
    private void Gravity()
    {
        if (!isGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
        }
        else
        {
            velocity.y = 0f;
        }
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
        Gizmos.DrawWireCube(transform.position + hitWallCheckOffset, hitWallCheckSize);
    }*/
    private void OnCollisionStay2D(Collision2D collision)
    {
/*        print(collision.gameObject.layer);
        print(groundedLayer);*/
        isGrounded = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
/*        print(collision.gameObject.layer);
        print(groundedLayer);*/
        isGrounded = false;
    }
}
