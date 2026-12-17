
using UnityEngine;

public class XWallMovement : MonoBehaviour
{
    [Header("Wall Slide")]
    [SerializeField] private float wallSlideSpeed = 2.5f;
    [SerializeField] private float wallInputThreshold = 0.1f;

    [Header("Wall Jump")]
    [SerializeField] private float wallJumpHorizontalForce = 8f;
    [SerializeField] private float wallJumpVerticalForce = 11f;
    [SerializeField] private float wallJumpStateDuration = 0.18f;

    public bool IsWallSliding { get; private set; }
    public bool IsWallJumping { get; private set; }

    private float wallJumpTimer;

    public void UpdateWallSlide(
        bool grounded,
        int wallDirection,
        float horizontalInput,
        float verticalVelocity,
        ref Vector2 velocity)
    {
        // Só desliza se estiver pressionando contra a parede.
        bool pressingAgainstWall =
            wallDirection != 0 &&
            horizontalInput * wallDirection > wallInputThreshold;

        IsWallSliding =
            !grounded &&
            pressingAgainstWall &&
            verticalVelocity < 0f;

        if (IsWallSliding)
        {
            velocity.y = Mathf.Max(
                velocity.y,
                -wallSlideSpeed
            );
        }
    }

    public void WallJump(
        int wallDirection,
        ref Vector2 velocity)
    {
        if (wallDirection == 0)
            return;

        IsWallSliding = false;
        IsWallJumping = true;

        wallJumpTimer = wallJumpStateDuration;

        velocity = new Vector2(
            -wallDirection * wallJumpHorizontalForce,
            wallJumpVerticalForce
        );
    }

    public void UpdateWallJump(float deltaTime)
    {
        if (!IsWallJumping)
            return;

        wallJumpTimer -= deltaTime;

        if (wallJumpTimer <= 0f)
            IsWallJumping = false;
    }
}
