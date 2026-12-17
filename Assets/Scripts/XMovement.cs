
using UnityEngine;

public class XMovement : MonoBehaviour
{
    [Header("Movement")]
    public float maxSpeed = 7f;
    public float acceleration = 45f;
    public float deceleration = 55f;

    [Header("Jump")]
    public float jumpForce = 12f;
    public float gravity = 35f;
    public float maxFallSpeed = 22f;

    [Header("Jump Assistance")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    private float coyoteTimer;
    private float jumpBufferTimer;

    public Vector2 Velocity { get; private set; }
    public bool HasBufferedJump => jumpBufferTimer > 0f;

    public void MoveHorizontal(float input, float deltaTime)
    {
        if (Mathf.Abs(input) > 0.01f)
        {
            Velocity = new Vector2(
                Mathf.MoveTowards(
                    Velocity.x,
                    input * maxSpeed,
                    acceleration * deltaTime
                ),
                Velocity.y
            );
        }
        else
        {
            Velocity = new Vector2(
                Mathf.MoveTowards(
                    Velocity.x,
                    0f,
                    deceleration * deltaTime
                ),
                Velocity.y
            );
        }
    }

    public void Jump()
    {
        Velocity = new Vector2(Velocity.x, jumpForce);
    }

    public void ApplyGravity(float deltaTime)
    {
        Velocity = new Vector2(
            Velocity.x,
            Mathf.Max(
                Velocity.y - gravity * deltaTime,
                -maxFallSpeed
            )
        );
    }

    public void StopHorizontal()
    {
        Velocity = new Vector2(0f, Velocity.y);
    }

    public void StopVertical()
    {
        Velocity = new Vector2(Velocity.x, 0f);
    }

    public void SetHorizontalVelocity(float speed)
    {
        Velocity = new Vector2(speed, Velocity.y);
    }

    public void SetVelocity(Vector2 velocity)
    {
        Velocity = velocity;
    }

    public void UpdateJumpTimers(bool isGrounded, bool jumpPressed)
    {
        if (isGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (jumpPressed)
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        coyoteTimer = Mathf.Max(0f, coyoteTimer);
        jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer);
    }

    public bool CanConsumeJump()
    {
        return coyoteTimer > 0f && jumpBufferTimer > 0f;
    }

    public void ConsumeJump()
    {
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;
    }
}
