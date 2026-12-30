using UnityEngine;

public class PlayerPhysics : MonoBehaviour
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
    public void Movement(float movement)
    {
        velocity.x = movement;
    }
    public void Jump(float velocityY)
    {
        velocity.y = velocityY;

        IsGrounded = false;
    }
    public float GetJumpHeight(float height)
    {
        return Mathf.Sqrt(2F * Mathf.Abs(gravity) * height);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + groundCheckOffset, groundCheckSize);
    }
}
