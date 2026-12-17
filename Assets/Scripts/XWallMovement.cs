
using UnityEngine;

public class XWallMovement : MonoBehaviour
{
    [Header("Wall Slide")]
    [SerializeField] private float wallSlideSpeed = 2.5f;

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
        float verticalVelocity,
        ref Vector2 velocity)
    {
        IsWallSliding =
            !grounded &&
            wallDirection != 0 &&
            verticalVelocity < 0f;

        if (IsWallSliding)
            velocity.y = Mathf.Max(
                velocity.y,
                -wallSlideSpeed
            );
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
