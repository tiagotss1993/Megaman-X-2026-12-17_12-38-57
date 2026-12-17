
using UnityEngine;

[RequireComponent(typeof(XMovement))]
[RequireComponent(typeof(XCollision))]
[RequireComponent(typeof(XDash))]
[RequireComponent(typeof(XWallMovement))]
[RequireComponent(typeof(XStateMachine))]
[RequireComponent(typeof(BoxCollider2D))]
public class XController : MonoBehaviour
{
    private XMovement movement;
    private XCollision collision;
    private XDash dash;
    private XWallMovement wall;
    private XStateMachine stateMachine;
    private XHealth health;
    private XDamageController damageController;

    private float horizontalInput;
    private float verticalInput;

    private bool dashPressed;

    private int facingDirection = 1;

    public int FacingDirection => facingDirection;
    public float VerticalInput => verticalInput;

    [Header("Ladder")]
    [SerializeField] private LayerMask ladderLayer;
    [SerializeField] private float ladderSpeed = 3f;
    [SerializeField] private float ladderCenterSpeed = 8f;
    [SerializeField] private float ladderExitSpeed = 5f;

    private BoxCollider2D playerCollider;
    private XLadder currentLadder;
    private bool isClimbing;

    private void Awake()
    {
        movement = GetComponent<XMovement>();
        collision = GetComponent<XCollision>();
        dash = GetComponent<XDash>();
        wall = GetComponent<XWallMovement>();
        stateMachine = GetComponent<XStateMachine>();
        health = GetComponent<XHealth>();
        damageController = GetComponent<XDamageController>();
        playerCollider = GetComponent<BoxCollider2D>();

        collision.IgnoreGroundWhileClimbing = false;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        bool jumpInput = Input.GetKeyDown(KeyCode.Space);

        movement.UpdateJumpTimers(
            collision.IsGrounded,
            jumpInput
        );

        if (Input.GetKeyDown(KeyCode.LeftShift))
            dashPressed = true;

        if (horizontalInput != 0)
            facingDirection = horizontalInput > 0 ? 1 : -1;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        // DEATH
        if (health != null && health.IsDead)
        {
            ExitLadder();

            stateMachine.ChangeState(XState.Dead);

            movement.SetVelocity(Vector2.zero);

            dash.StopDash();
            dashPressed = false;

            return;
        }

        // LADDER DETECTION
        UpdateLadderDetection();

        // LADDER MOVEMENT
        if (HandleLadderMovement(dt))
            return;

        // HURT / KNOCKBACK
        if (damageController != null &&
            damageController.IsInvulnerable)
        {
            movement.ApplyGravity(dt);

            Vector2 hurtVelocity = movement.Velocity;

            collision.Move(ref hurtVelocity, dt);

            movement.SetVelocity(hurtVelocity);

            // Sai automaticamente pelo topo da escada.
            if (verticalInput > 0.1f && collision.HitCeiling)
            {
                isClimbing = false;
                currentLadder = null;
                movement.StopVertical();
                return;
            }

            // Sai automaticamente pela base da escada.
            if (verticalInput < -0.1f && collision.IsGrounded)
            {
                isClimbing = false;
                currentLadder = null;
                movement.StopVertical();
                return ;
            }

            if (collision.HitWall)
                movement.StopHorizontal();

            if (collision.HitCeiling ||
                (collision.IsGrounded && hurtVelocity.y < 0f))
            {
                movement.StopVertical();
            }

            UpdateCharacterState();

            return;
        }

        // Atualizar detecção das paredes
        collision.CheckWalls();

        // RESET AIR DASH
        if (collision.IsGrounded)
            dash.ResetAirDash();

        // WALL JUMP
        if (movement.HasBufferedJump &&
            !collision.IsGrounded &&
            collision.WallDirection != 0)
        {
            dash.StopDash();

            Vector2 wallJumpVelocity = movement.Velocity;

            wall.WallJump(
                collision.WallDirection,
                ref wallJumpVelocity
            );

            movement.SetVelocity(wallJumpVelocity);

            facingDirection = -collision.WallDirection;

            movement.ConsumeJump();
        }

        // NORMAL JUMP / COYOTE TIME
        else if (movement.CanConsumeJump())
        {
            dash.StopDash();

            movement.Jump();

            movement.ConsumeJump();
        }

        // DASH INPUT
        if (dashPressed)
        {
            dash.StartDash(
                facingDirection,
                collision.IsGrounded
            );
        }

        dashPressed = false;

        // DASH MOVEMENT
        bool airDashing = dash.IsDashing && dash.IsAirDashing;

        if (dash.IsDashing)
        {
            dash.UpdateDash(dt);

            if (dash.IsDashing)
            {
                if (dash.IsAirDashing)
                {
                    // DASH AÉREO: movimento em linha reta.
                    movement.SetVelocity(new Vector2(
                        dash.GetDashVelocity(),
                        0f
                    ));
                }
                else
                {
                    // DASH TERRESTRE.
                    movement.SetHorizontalVelocity(
                        dash.GetDashVelocity()
                    );
                }
            }
        }
        else
        {
            movement.MoveHorizontal(
                horizontalInput,
                dt
            );
        }

        // WALL SLIDE
        if (!dash.IsAirDashing)
        {
            Vector2 currentVelocity = movement.Velocity;

            wall.UpdateWallSlide(
                collision.IsGrounded,
                collision.WallDirection,
                horizontalInput,
                currentVelocity.y,
                ref currentVelocity
            );

            movement.SetVelocity(currentVelocity);
        }

        // GROUND
        if (collision.IsGrounded &&
            movement.Velocity.y < 0f)
        {
            movement.StopVertical();
        }

        // GRAVITY
        if (!dash.IsAirDashing)
            movement.ApplyGravity(dt);

        // COLLISION RESOLUTION
        Vector2 velocity = movement.Velocity;

        collision.Move(ref velocity, dt);

        movement.SetVelocity(velocity);

        if (collision.HitWall)
        {
            movement.StopHorizontal();

            dash.StopDash();
        }

        if (collision.HitCeiling ||
            (collision.IsGrounded && velocity.y < 0f))
        {
            movement.StopVertical();
        }

        // RESET AIR DASH
        if (collision.IsGrounded)
            dash.ResetAirDash();

        // WALL JUMP TIMER
        wall.UpdateWallJump(dt);

        // CHARACTER STATE
        UpdateCharacterState();
    }

    private void UpdateCharacterState()
    {
        XState newState;

        if (health != null && health.IsDead)
        {
            newState = XState.Dead;
        }
        else if (damageController != null &&
                 damageController.IsInvulnerable)
        {
            newState = XState.Hurt;
        }
        else if (dash.IsDashing)
        {
            newState = XState.Dashing;
        }
        else if (wall.IsWallJumping)
        {
            newState = XState.WallJumping;
        }
        else if (wall.IsWallSliding)
        {
            newState = XState.WallSliding;
        }
        else if (collision.IsGrounded)
        {
            newState = Mathf.Abs(horizontalInput) > 0.01f
                ? XState.Running
                : XState.Idle;
        }
        else if (movement.Velocity.y > 0f)
        {
            newState = XState.Jumping;
        }
        else
        {
            newState = XState.Falling;
        }

        stateMachine.ChangeState(newState);
    }

    // LADDER DETECTION
    private void UpdateLadderDetection()
    {
        Bounds playerBounds = playerCollider.bounds;

        Collider2D ladderHit = Physics2D.OverlapBox(
            playerBounds.center,
            playerBounds.size,
            0f,
            ladderLayer
        );

        //XLadder detectedLadder = ladderHit != null
        //    ? ladderHit.GetComponentInParent<XLadder>()
        //    : null;
        currentLadder = ladderHit != null
            ? ladderHit.GetComponent<XLadder>()
            : null;

        if (isClimbing && currentLadder == null)
            ExitLadder();
        ////if (detectedLadder != null)
        //{
        //    currentLadder = detectedLadder;
        //}
        //else if (!isClimbing)
        //{
        //    currentLadder = null;
        //}

        // START CLIMBING
        if (!isClimbing &&
            currentLadder != null &&
            Mathf.Abs(verticalInput) /*> 0.01f*/ != 0)
        {
            isClimbing = true;

            collision.IgnoreGroundWhileClimbing = true;

            dash.StopDash();
            dashPressed = false;

            movement.SetVelocity(Vector2.zero);
        }
    }

    // LADDER MOVEMENT
    private bool HandleLadderMovement(float deltaTime)
    {
        if (!isClimbing)
        {
            collision.IgnoreGroundWhileClimbing = false;
            return false;
        }

        if (currentLadder == null)
        {
            ExitLadder();
            return false;
        }

        // JUMP TO LEAVE THE LADDER
        if (movement.HasBufferedJump)
        {
            ExitLadder();

            dash.StopDash();

            movement.Jump();
            movement.ConsumeJump();

            return false;
        }

        // EXIT LADDER HORIZONTALLY
        //if (Mathf.Abs(horizontalInput) > 0.1f)
        //{
        //    ExitLadder();

        //    movement.SetVelocity(new Vector2(
        //        horizontalInput * ladderExitSpeed,
        //        0f
        //    ));

        //    return false;
        //}

        // CENTER X ON THE LADDER
        float ladderCenterX = currentLadder.Bounds.center.x;

        Vector3 position = transform.position;

        position.x = Mathf.MoveTowards(
            position.x,
            ladderCenterX,
            ladderCenterSpeed * deltaTime
        );

        transform.position = position;

        // VERTICAL MOVEMENT WITHOUT GRAVITY
        Vector2 velocity = new Vector2(
            0f,
            verticalInput * ladderSpeed
        );

        collision.Move(ref velocity, deltaTime);

        movement.SetVelocity(velocity);

        // EXIT AT THE TOP
        // X leaves the ladder only after reaching the platform.
        if (currentLadder == null && verticalInput > 0.1f && collision.IsGrounded)
        {
            ExitLadder();

            movement.StopVertical();

            return false;
        }

        // EXIT AT THE BASE
        if (verticalInput < -0.1f && collision.IsGrounded)
        {
            ExitLadder();

            movement.StopVertical();

            return false;
        }

        stateMachine.ChangeState(XState.Ladder);

        return true;
    }

    // EXIT LADDER AND RESTORE COLLISIONS
    private void ExitLadder()
    {
        if (isClimbing)
        {
            // Recupera o dash aéreo ao sair da escada.
            dash.ResetAirDash();
        }

        isClimbing = false;

        currentLadder = null;

        collision.IgnoreGroundWhileClimbing = false;
    }
}
