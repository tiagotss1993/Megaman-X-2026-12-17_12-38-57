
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
    private bool ladderExitLock;

    public int FacingDirection => facingDirection;
    public float VerticalInput => verticalInput;

    [Header("Ladder")]
    [SerializeField] private LayerMask ladderLayer;
    [SerializeField] private float ladderSpeed = 3f;
    [SerializeField] private float ladderCenterSpeed = 8f;
    //[SerializeField] private float ladderExitSpeed = 5f;

    private BoxCollider2D playerCollider;
    private XLadder currentLadder;
    private bool isClimbing;

    public bool IsClimbing => isClimbing;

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

        if (isClimbing)
        {
            stateMachine.ChangeState(XState.Ladder);
            return;
        }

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
        if (isClimbing)
            return;

        //// Aguarda o jogador soltar o comando vertical.
        //if (ladderExitLock)
        //{
        //    if (Mathf.Abs(verticalInput) <= 0.1f)
        //        ladderExitLock = false;

        //    return;
        //}

        Bounds playerBounds = playerCollider.bounds;

        Collider2D ladderHit = Physics2D.OverlapBox(
            playerBounds.center,
            playerBounds.size,
            0f,
            ladderLayer
        );

        currentLadder = ladderHit != null
            ? ladderHit.GetComponentInParent<XLadder>()
            : null;

        if (currentLadder != null &&
            Mathf.Abs(verticalInput) > 0.1f)
        {
            EnterLadder();
        }
    }

    private void EnterLadder()
    {
        if (currentLadder == null)
            return;

        isClimbing = true;

        collision.IgnoreGroundWhileClimbing = true;

        // Cancela o dash em andamento.
        dash.StopDash();
        dashPressed = false;

        // Recupera o dash ao entrar na escada,
        // igual ao comportamento original.
        dash.ResetAirDash();

        movement.SetVelocity(Vector2.zero);

        stateMachine.ChangeState(XState.Ladder);
    }

    // LADDER MOVEMENT
    private bool HandleLadderMovement(float deltaTime)
    {
        if (!isClimbing)
            return false;

        // Descarta o comando de Dash enquanto estiver na escada.
        dashPressed = false;

        if (currentLadder == null)
        {
            ExitLadder();
            return false;
        }

        // =====================================
        // SAIR DA ESCADA E CAIR
        // =====================================

        if (movement.HasBufferedJump)
        {
            ladderExitLock = true;

            dashPressed = false;

            dash.StopDash();

            ExitLadder();

            // Zera a velocidade sem executar o pulo.
            movement.SetVelocity(Vector2.zero);

            // Consome o comando de pulo.
            movement.ConsumeJump();

            // Entra diretamente no estado de queda.
            stateMachine.ChangeState(XState.Falling);

            // Impede o processamento dos demais movimentos.
            return true;
        }

        Bounds ladderBounds = currentLadder.Bounds;

        // =====================================
        // CENTRALIZA O PERSONAGEM NA ESCADA
        // =====================================

        float ladderCenterX = ladderBounds.center.x;
        float playerCenterX = playerCollider.bounds.center.x;

        float difference = ladderCenterX - playerCenterX;

        if (Mathf.Abs(difference) > 0.01f)
        {
            Vector3 position = transform.position;

            position.x += Mathf.MoveTowards(
                0f,
                difference,
                ladderCenterSpeed * deltaTime
            );

            transform.position = position;
        }

        // =====================================
        // MOVIMENTO VERTICAL
        // =====================================

        Vector2 velocity = new Vector2(
            0f,
            verticalInput * ladderSpeed
        );

        collision.Move(ref velocity, deltaTime);

        movement.SetVelocity(Vector2.zero);

        Bounds playerBounds = playerCollider.bounds;

        // =====================================
        // SAÍDA PELO TOPO
        // =====================================

        if (verticalInput > 0.01f &&
            playerBounds.min.y >= ladderBounds.max.y)
        {
            Vector3 position = transform.position;

            float feetOffset =
                transform.position.y - playerBounds.min.y;

            position.y = ladderBounds.max.y + feetOffset;

            transform.position = position;

            collision.CheckGround();

            if (collision.IsGrounded)
            {
                ExitLadder();

                movement.SetVelocity(Vector2.zero);

                return true;
            }

            // Permanece na escada se não houver plataforma.
            movement.SetVelocity(Vector2.zero);

            stateMachine.ChangeState(XState.Ladder);

            return true;
        }

        // =====================================
        // SAÍDA PELA BASE
        // =====================================

        playerBounds = playerCollider.bounds;

        if (verticalInput < -0.01f &&
            playerBounds.max.y < ladderBounds.min.y)
        {
            ExitLadder();

            movement.SetVelocity(Vector2.zero);

            stateMachine.ChangeState(XState.Falling);

            return true;
        }

        // =====================================
        // CONTINUA NA ESCADA
        // =====================================

        stateMachine.ChangeState(XState.Ladder);

        return true;
    }


    // EXIT LADDER AND RESTORE COLLISIONS
    private void ExitLadder()
    {
        isClimbing = false;

        currentLadder = null;

        collision.IgnoreGroundWhileClimbing = false;

        // Descarta qualquer comando de Dash pendente.
        dashPressed = false;

        dash.StopDash();
    }
}
