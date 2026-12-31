using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Data")]
    public Vector2 velocity;
    public bool isGrabbed;
    private Collider2D col;
    public PlayerGrab playerGrab;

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
    public float deceleration { get; private set; }
    public float decelerationTime;
    public float maxSpeed;

    [Header("Collisions")]
    public bool hasCollidedWithObj;
    public float xKnockbackPower;
    public float yKnockbackPower;

    [Header("Throwing")]
    public Coroutine throwCoroutine;
    public bool isThrown;
    public float delay;
    public float throwDeceleration;
    public BoxShake boxShake;
    public float boxShakeFrequency;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        boxShake = GetComponent<BoxShake>();

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        terminalVelocity = gravity * apexTime;

        deceleration = maxSpeed / decelerationTime;
    }

    public void SimulateUpdate()
    {
        if(isThrown) 
        {
            if (throwCoroutine == null)
            {
                throwCoroutine = StartCoroutine(ThrowObjUpdate());                
            }
            else
            {
                StopCoroutine(ThrowObjUpdate());
            }
            return; 
        }

        if (isGrabbed)
        {
            isGravity = false;
            return;
        }
        else if(throwCoroutine == null)
        {
            Gravity();
        }

        GroundedCheck();

        if (isGrounded)
        {
            isGravity = false;

            Friction();
            
            velocity.y = 0f;
        }
    }
    public void InitializePlayerGrab(PlayerGrab playerGrabScript)
    {
        playerGrab = playerGrabScript;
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
        isGrounded = false;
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
    }
    private void Gravity()
    {        
        velocity.y += gravity * Time.deltaTime;
        velocity.y = Mathf.Clamp(velocity.y, terminalVelocity, velocity.y);
    }
    public void Friction()
    {
        velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
        //velocity.y = Mathf.MoveTowards(velocity.y, 0, deceleration * Time.deltaTime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Interactable"))
        {
            if (playerGrab)
            {
                playerGrab.Release();
            }
            isGravity = true;
            ReleaseBox();
            Vector2 directionalMovement = velocity;
            
            velocity = Vector2.zero;

            //velocity = KnockbackPower(xKnockbackPower, yKnockbackPower, directionalMovement);
        }
    }
    private void GroundedCheck()
    {
        //isGrounded = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);

        isGrounded = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject)
                continue;

            isGrounded = true;
            break;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
    }
    private Vector2 KnockbackPower(float xPower, float yPower, Vector2 directionalMovement)
    {
        float xKnockback = xPower * -directionalMovement.x;
        float yKnockback = yPower * directionalMovement.y;

        print("xKnockback: " + xKnockback + ", " + "yKnockback: " + yKnockback);


        return new Vector2(xKnockback, yKnockback);
    }
    public void ThrowObj(float xPower, float xDirection)
    {
        isThrown = true;

        velocity.x = xPower * xDirection;
        velocity.y = 0f;
    }
    private IEnumerator ThrowObjUpdate()
    {
        isGravity = false;
        isGrabbed = false;
        yield return null;

        while (velocity.x != 0f)
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, throwDeceleration * Time.deltaTime);

            yield return null;
        }
        yield return new WaitForSeconds(delay);

        boxShake.StartShakeCoroutine(boxShakeFrequency);

        yield return new WaitForSeconds(delay);

        isGravity = true;
        isThrown = false;
        throwCoroutine = null;
        boxShake.StopShakeCoroutine();

        yield return null;
    }
}
