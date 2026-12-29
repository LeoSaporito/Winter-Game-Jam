using System;
using Unity.VisualScripting;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Data")]
    public Vector2 velocity;
    public bool isGrabbed;

    [Header("Rigidbody")]
    private Rigidbody2D rb;
    public float decreaseMass;
    public float increaseMass;

    [Header("Gravity")]
    private float gravity;
    public float apexHeight;
    public float apexTime;
    private float terminalVelocity;
    public bool isGravity;

    [Header("Grounded Check")]
    public bool isGrounded;
    public Vector3 groundCheckOffset;
    public Vector3 groundCheckSize;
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
        GroundedCheck();        
    }
    public void Movement(Vector2 movementVelocity)
    {
        velocity.x = movementVelocity.x;
        velocity.y = movementVelocity.y;
    }
    public void MoveBox(GameObject grabbedObj, Vector2 movementVelocity)
    {
        rb.mass = decreaseMass;

        Movement(movementVelocity);

        isGrabbed = true;

        isGravity = false;
    }
    public void ReleaseBox()
    {
        rb.mass = increaseMass;
        isGrabbed = false;
    }

    public void SimulateFixedUpdate()
    {
        rb.linearVelocity = velocity;

        Gravity();
    }
    private void Gravity()
    {
        if (isGrabbed)
        {
            return;
        }
        else if (!isGravity && isGrounded && !isGrabbed)
        {
            velocity.y = 0f;
            Friction();

            return;
        }
        else if (isGravity && !isGrounded && !isGrabbed ||
            isGravity && isGrounded && !isGrabbed)
        {
            velocity.x = 0f;

            velocity.y += gravity * Time.fixedDeltaTime;
            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);

            return;
        }    
    }
    public void Friction()
    {
        velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
    }

    private void GroundedCheck()
    {
        isGrounded = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);
    }

    /*private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
        Gizmos.DrawWireCube(transform.position + hitWallCheckOffset, hitWallCheckSize);
    }*/
    private void OnCollisionEnter2D(Collision2D collision)
    {
/*        print(collision.gameObject.layer);
        print(groundedLayer);*/
        
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Interactable") && !this)
        {
            isGravity = true;

            velocity = Vector2.zero;
        }
    }
/*    private void OnCollisionExit2D(Collision2D collision)
    {
        *//*        print(collision.gameObject.layer);
                print(groundedLayer);*//*

        isGravity = false;
    }*/
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
    }
    private void CollisionKnockback()
    {
        int direction = (int)Mathf.Sign(velocity.x);
    }
}
