using System;
using Unity.VisualScripting;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Data")]
    public Vector2 velocity;
    public bool isGrabbed;
    private Collider2D col;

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
        col = GetComponent<Collider2D>();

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
        else if (!isGravity && !isGrabbed)
        {
            Friction();

            return;
        }
        else if (isGrounded)
        {
            velocity.y = 0f;
        }
        else if (isGravity && !isGrabbed)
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
        velocity.y = Mathf.MoveTowards(velocity.y, 0, deceleration * Time.deltaTime);
    }

    private void GroundedCheck()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);

        foreach (Collider2D hit in hits)
        {
            if (hit == col) { continue; }
            
            isGrounded = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);            
        }

        //Collider2D hit = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {        
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Interactable"))
        {
            isGravity = true;

            velocity = Vector2.zero;
        }
    }
/*    private void OnCollisionExit2D(Collision2D collision)
    {
        print(collision.gameObject.layer);
        print(groundedLayer);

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
