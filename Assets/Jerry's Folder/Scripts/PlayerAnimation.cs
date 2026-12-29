using System.Collections;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public enum AnimationState
    {
        IdleState,
        WalkState,
        JumpState,
        FallState
    }

    private AnimationState currentState;

    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private PlayerMovement playerMovement;

    private int Idle;
    private int IdleTransition;
    private int Walk;
    private int WalkTransition;
    private int Jump;
    private int JumpTransition;
    private int Fall;
    private int FallTransition;

    [SerializeField] private float frameRate = 8f;
    [SerializeField] private float frameDuration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
        playerRb = GetComponentInParent<Rigidbody2D>();
        playerMovement = GetComponentInParent<PlayerMovement>();

        Idle = Animator.StringToHash("PlayerIdle");
        IdleTransition = Animator.StringToHash("PlayerIdleTransition");
        Walk = Animator.StringToHash("PlayerWalk");
        WalkTransition = Animator.StringToHash("PlayerWalkTransition");
        Jump = Animator.StringToHash("PlayerJump");
        JumpTransition = Animator.StringToHash("PlayerJumpTransition");
        Fall = Animator.StringToHash("PlayerFall");
        FallTransition = Animator.StringToHash("PlayerFallTransition");

        frameDuration = 1f / frameDuration;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ChangeState()
    {
        AnimationState targetState;
    }

    private void PlayAnimation(AnimationState state)
    {
        switch (state)
        {
            case AnimationState.FallState:
                StartCoroutine(TriggerAnimationSequence(FallTransition, Fall, 2));
                break;
            case AnimationState.JumpState:
                StartCoroutine(TriggerAnimationSequence(JumpTransition, Jump, 1));
                break;
            case AnimationState.WalkState:
                StartCoroutine(TriggerAnimationSequence(WalkTransition, Walk, 1));
                break;
            case AnimationState.IdleState:
                StartCoroutine(TriggerAnimationSequence(IdleTransition, Idle, 1));
                break;

        }
    }

    private IEnumerator TriggerAnimationSequence(int transitionAnimation, int animation, int transitionFrameLength)
    {
        animator.CrossFade(transitionAnimation, 0, 0);

        yield return new WaitForSeconds(frameDuration * transitionFrameLength);

        animator.CrossFade(animation, 0, 0);
    }
}
