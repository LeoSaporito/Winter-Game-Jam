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
    private Coroutine currentTransition;
    private bool wasGrounded = false;

    [SerializeField] private ParticleSystem StepParticles;
    [SerializeField] private ParticleSystem JumpParticles;
    [SerializeField] private ParticleSystem LandParticles;

    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerPhysics playerPhysics;

    private int Idle;
    private int IdleTransition;
    private int Walk;
    private int WalkTransition;
    private int Jump;
    private int JumpTransition;
    private int Fall;
    private int FallTransition;

    [SerializeField] private float frameRate = 8f;
    [SerializeField] private float frameDuration = 1f;

    [SerializeField] private AudioClip step1Sfx;
    [SerializeField] private AudioClip step2Sfx;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip landSfx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
        playerRb = GetComponentInParent<Rigidbody2D>();
        playerMovement = GetComponentInParent<PlayerMovement>();
        playerPhysics = GetComponentInParent<PlayerPhysics>();

        Idle = Animator.StringToHash("PlayerIdle");
        IdleTransition = Animator.StringToHash("PlayerIdleTransition");
        Walk = Animator.StringToHash("PlayerWalk");
        WalkTransition = Animator.StringToHash("PlayerWalkTransition");
        Jump = Animator.StringToHash("PlayerJump");
        JumpTransition = Animator.StringToHash("PlayerJumpTransition");
        Fall = Animator.StringToHash("PlayerFall");
        FallTransition = Animator.StringToHash("PlayerFallTransition");

        frameDuration = 1f / frameRate;
    }

    // Update is called once per frame
    void Update()
    {
        ChangeState();

        if (!wasGrounded && playerPhysics.IsGrounded)
        {
            PlayLandParticles();
        }

        wasGrounded = playerPhysics.IsGrounded;
    }

    private void ChangeState()
    {
        AnimationState targetState;

        if (!playerPhysics.IsGrounded)
            targetState = playerRb.linearVelocityY < 0 ? AnimationState.FallState : AnimationState.JumpState;
        else
            targetState = playerMovement.directionalInput.x == 0 ? AnimationState.IdleState : AnimationState.WalkState;

        if (currentState != targetState)
        {
            currentState = targetState;
            PlayAnimation(targetState);
        }
    }

    private void PlayAnimation(AnimationState state)
    {
        if (currentTransition  != null) 
            StopCoroutine(currentTransition);

        switch (state)
        {
            case AnimationState.FallState:
                currentTransition = StartCoroutine(TriggerAnimationSequence(FallTransition, Fall, 2));
                break;
            case AnimationState.JumpState:
                currentTransition = StartCoroutine(TriggerAnimationSequence(JumpTransition, Jump, 1));
                break;
            case AnimationState.WalkState:
                currentTransition = StartCoroutine(TriggerAnimationSequence(WalkTransition, Walk, 1));
                break;
            case AnimationState.IdleState:
                currentTransition = StartCoroutine(TriggerAnimationSequence(IdleTransition, Idle, 1));
                break;

        }
    }

    private IEnumerator TriggerAnimationSequence(int transitionAnimation, int animation, int transitionFrameLength)
    {
        animator.CrossFade(transitionAnimation, 0, 0);

        yield return new WaitForSeconds(frameDuration * transitionFrameLength);

        animator.CrossFade(animation, 0, 0);

        currentTransition = null;
    }

    public void PlayStepParticles()
    {
        int randomInt = Random.Range(0, 1);

        AudioClip randomClip = randomInt == 0 ? step1Sfx : step2Sfx;

        StepParticles.Play();
        SoundManager.instance.PlaySoundClip(randomClip, transform, .5f);
    }

    public void PlayJumpParticles()
    {
        JumpParticles.Play();
        SoundManager.instance.PlaySoundClip(jumpSfx, transform, 2);
    }

    public void PlayLandParticles()
    {
        LandParticles.Play();
        SoundManager.instance.PlaySoundClip(landSfx, transform, 2);
    }
}
