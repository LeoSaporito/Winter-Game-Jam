using UnityEngine;

public class PhysicsObject : MonoBehaviour
{
    [Header("Data")]
    public Vector2 velocity;
    private Rigidbody2D rb;

    [Header("Gravity")]
    public float mass;
    private float gravity;
    public float apexHeight;
    public float apexTime;
    private float terminalVelocity;

    [Header("Ground Check")]
    public bool IsGrounded { get; private set; }
    public Vector3 groundCheckOffset;
    public Vector3 groundCheckSize;
    public LayerMask groundedLayer;

    [Header("Side Check")]
    public bool HitWall;
    //{ get; private set; }
    public Vector3 hitWallCheckOffset;
    public Vector3 hitWallCheckSize;
    public LayerMask wallLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        terminalVelocity = gravity * apexTime;
    }
    void Start()
    {
    }
    public void SimulateUpdate()
    {
        GroundCheck();
        HitWallCheck();
    }
    public void SimulateFixedUpdate()
    {
        Gravity();

        rb.linearVelocity = velocity;
    }
    private void Gravity()
    {
        if (!IsGrounded)
        {
            velocity.y += gravity * Time.fixedDeltaTime;
        }
        else
        {
            velocity.y = 0f;
        }

        print("Velocity Y: " + velocity.y);
        print("IsGrounded: " + IsGrounded);
    }
    private void GroundCheck()
    {
        if (velocity.y > 0)
        {
            IsGrounded = false;
            
            return;
        }

        IsGrounded = Physics2D.OverlapBox(transform.position + groundCheckOffset, groundCheckSize, 0, groundedLayer);
    }
    private void HitWallCheck()
    {
        if (HitWall)
        {
            velocity.x = 0f;
        }

        HitWall = Physics2D.OverlapBox(transform.position + hitWallCheckOffset, hitWallCheckSize, 0, wallLayer);
    }
    public void Movement(float movement)
    {
        velocity.x = movement;

        HitWall = false;
    }
    public void Jump(float velocityY)
    {
        print("Jump called!");
        print("IsGrounded: " + IsGrounded);
        print("Jump velocity: " + velocityY);

        velocity.y = velocityY;

        IsGrounded = false;

        //print("recieved from physics object");
    }
    public float GetJumpHeight(float height)
    {
        return Mathf.Sqrt(2F * Mathf.Abs(gravity) * height);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
        Gizmos.DrawWireCube(transform.position + hitWallCheckOffset, hitWallCheckSize);
    }
}
