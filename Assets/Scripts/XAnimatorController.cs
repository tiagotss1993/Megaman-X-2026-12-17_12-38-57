
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class XAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XStateMachine stateMachine;
    [SerializeField] private XController controller;
    [SerializeField] private XMovement movement;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Animation Names")]
    [SerializeField] private string idleAnimation = "Idle";
    [SerializeField] private string runAnimation = "Run";
    [SerializeField] private string jumpAnimation = "Jump";
    [SerializeField] private string fallAnimation = "Fall";
    [SerializeField] private string dashAnimation = "Dash";
    [SerializeField] private string wallSlideAnimation = "WallSlide";
    [SerializeField] private string wallJumpAnimation = "WallJump";
    [SerializeField] private string hurtAnimation = "Hurt";

    private Animator animator;
    private XState lastState;
    private bool initialized;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (stateMachine == null)
            stateMachine = GetComponent<XStateMachine>();

        if (controller == null)
            controller = GetComponent<XController>();

        if (movement == null)
            movement = GetComponent<XMovement>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        UpdateFacingDirection();
        UpdateAnimation();
    }

    private void UpdateFacingDirection()
    {
        if (spriteRenderer == null || controller == null)
            return;

        // Assumes the original sprite faces right.
        spriteRenderer.flipX =
            controller.FacingDirection < 0;
    }

    private void UpdateAnimation()
    {
        if (stateMachine == null)
            return;

        XState currentState = stateMachine.CurrentState;

        if (initialized && currentState == lastState)
            return;

        string animationName = GetAnimationName(currentState);

        if (string.IsNullOrEmpty(animationName))
            return;

        int animationHash =
            Animator.StringToHash(animationName);

        if (!animator.HasState(0, animationHash))
        {
            Debug.LogWarning(
                "Animation not found: " + animationName
            );
            return;
        }

        animator.Play(animationHash, 0, 0f);

        lastState = currentState;
        initialized = true;
    }

    private string GetAnimationName(XState state)
    {
        switch (state)
        {
            case XState.Idle:
                return idleAnimation;

            case XState.Running:
                return runAnimation;

            case XState.Jumping:
                return jumpAnimation;

            case XState.Falling:
                return fallAnimation;

            case XState.Dashing:
                return dashAnimation;

            case XState.WallSliding:
                return wallSlideAnimation;

            case XState.WallJumping:
                return wallJumpAnimation;
            case XState.Hurt:
                return hurtAnimation;

            case XState.Dead:
                return "Dead";

            default:
                return idleAnimation;
        }
    }
}
