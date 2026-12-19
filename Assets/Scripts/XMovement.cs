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

    [Header("Multi Jump")]
    [Min(1)]
    public int jumpMax = 1;

    [SerializeField]
    private int jumpCount = 0;

    [Header("Jump Assistance")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    private float coyoteTimer;
    private float jumpBufferTimer;

    private bool wasGrounded;

    public Vector2 Velocity { get; private set; }

    public bool HasBufferedJump => jumpBufferTimer > 0f;

    public int JumpCount => jumpCount;

    public int RemainingJumps =>
        Mathf.Max(0, jumpMax - jumpCount);

    // =====================================
    // HORIZONTAL MOVEMENT
    // =====================================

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

    // =====================================
    // JUMP
    // =====================================

    public void Jump()
    {
        if (jumpCount >= jumpMax)
            return;

        Velocity = new Vector2(
            Velocity.x,
            jumpForce
        );

        jumpCount++;
    }

    // =====================================
    // RESET JUMP
    // =====================================

    public void ResetJumpCount()
    {
        jumpCount = 0;
    }

    // =====================================
    // GRAVITY
    // =====================================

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

    // =====================================
    // STOP MOVEMENT
    // =====================================

    public void StopHorizontal()
    {
        Velocity = new Vector2(
            0f,
            Velocity.y
        );
    }

    public void StopVertical()
    {
        Velocity = new Vector2(
            Velocity.x,
            0f
        );
    }

    public void SetHorizontalVelocity(float speed)
    {
        Velocity = new Vector2(
            speed,
            Velocity.y
        );
    }

    public void SetVelocity(Vector2 velocity)
    {
        Velocity = velocity;
    }

    // =====================================
    // JUMP TIMERS
    // =====================================

    public void UpdateJumpTimers(
        bool isGrounded,
        bool jumpPressed)
    {
        // Resetar os saltos ao tocar no chão.
        if (isGrounded)
        {
            ResetJumpCount();
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;

            // Se saiu da plataforma sem pular,
            // considera o primeiro salto utilizado
            // quando o Coyote Time terminar.
            if (coyoteTimer <= 0f && jumpCount == 0)
                jumpCount = 1;
        }

        // Armazenar o comando de pulo.
        if (jumpPressed)
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        coyoteTimer = Mathf.Max(0f, coyoteTimer);
        jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer);

        wasGrounded = isGrounded;
    }

    // =====================================
    // CAN JUMP
    // =====================================

    public bool CanConsumeJump()
    {
        if (jumpBufferTimer <= 0f)
            return false;

        if (jumpCount >= jumpMax)
            return false;

        // Primeiro salto no chão ou Coyote Time.
        if (jumpCount == 0)
            return coyoteTimer > 0f;

        // Saltos adicionais no ar.
        return true;
    }

    // =====================================
    // CONSUME JUMP
    // =====================================

    public void ConsumeJump()
    {
        coyoteTimer = 0f;
        jumpBufferTimer = 0f;
    }
}