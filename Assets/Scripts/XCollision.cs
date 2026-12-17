
using UnityEngine;

public class XCollision : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider2D playerCollider;

    [Header("Collision")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float skinWidth = 0.02f;
    [SerializeField] private float groundCheckDistance = 0.06f;

    [Header("Ladder")]
    public bool IgnoreGroundWhileClimbing { get; set; }

    public bool IsGrounded { get; private set; }
    public bool HitWall { get; private set; }
    public bool HitCeiling { get; private set; }

    public int WallDirection { get; private set; }

    private void Awake()
    {
        if (playerCollider == null)
            playerCollider = GetComponent<BoxCollider2D>();
    }

    public void Move(ref Vector2 velocity, float deltaTime)
    {
        HitWall = false;
        HitCeiling = false;
        IsGrounded = false;

        Vector2 movement = velocity * deltaTime;

        // Horizontal movement
        if (Mathf.Abs(movement.x) > 0.0001f)
        {
            Bounds bounds = playerCollider.bounds;

            Vector2 size = new Vector2(bounds.size.x, bounds.size.y) - Vector2.one * skinWidth * 2f;

            RaycastHit2D hit = Physics2D.BoxCast(
                bounds.center,
                size,
                0f,
                Vector2.right * Mathf.Sign(movement.x),
                Mathf.Abs(movement.x) + skinWidth,
                groundLayer
            );

            if (hit.collider != null)
            {
                float allowedDistance =
                    Mathf.Max(0f, hit.distance - skinWidth);

                movement.x =
                    Mathf.Sign(movement.x) * allowedDistance;

                velocity.x = 0f;
                HitWall = true;
            }
        }

        transform.position += new Vector3(
            movement.x, 0f, 0f
        );

        // Vertical movement
        if (Mathf.Abs(movement.y) > 0.0001f)
        {
            bool ignoreGround =
                IgnoreGroundWhileClimbing &&
                movement.y > 0f;

            if (!ignoreGround)
            {
                Bounds bounds = playerCollider.bounds;

                Vector2 size = new Vector2(bounds.size.x, bounds.size.y) -
                    Vector2.one * skinWidth * 2f;

                Vector2 direction =
                    Vector2.up * Mathf.Sign(movement.y);

                RaycastHit2D hit = Physics2D.BoxCast(
                    bounds.center,
                    size,
                    0f,
                    direction,
                    Mathf.Abs(movement.y) + skinWidth,
                    groundLayer
                );

                if (hit.collider != null)
                {
                    float allowedDistance =
                        Mathf.Max(0f, hit.distance - skinWidth);

                    movement.y =
                        Mathf.Sign(movement.y) * allowedDistance;

                    velocity.y = 0f;

                    if (direction.y < 0f)
                        IsGrounded = true;
                    else
                        HitCeiling = true;
                }
            }
        }

        transform.position += new Vector3(
            0f, movement.y, 0f
        );

        CheckGround();
        CheckWalls();
    }

    private void CheckGround()
    {
        Bounds bounds = playerCollider.bounds;

        Vector2 size = new Vector2(bounds.size.x, bounds.size.y) -
            Vector2.one * skinWidth * 2f;

        RaycastHit2D hit = Physics2D.BoxCast(
            bounds.center,
            size,
            0f,
            Vector2.down,
            groundCheckDistance + skinWidth,
            groundLayer
        );

        IsGrounded = hit.collider != null;
    }

    // -1 = parede à esquerda
    //  1 = parede à direita
    //  0 = nenhuma parede

    public void CheckWalls()
    {
        Bounds bounds = playerCollider.bounds;

        Vector2 size = new Vector2(bounds.size.x, bounds.size.y) -
            Vector2.one * skinWidth * 2f;

        RaycastHit2D rightHit = Physics2D.BoxCast(
            bounds.center,
            size,
            0f,
            Vector2.right,
            skinWidth + 0.04f,
            groundLayer
        );

        RaycastHit2D leftHit = Physics2D.BoxCast(
            bounds.center,
            size,
            0f,
            Vector2.left,
            skinWidth + 0.04f,
            groundLayer
        );

        if (rightHit.collider != null)
            WallDirection = 1;
        else if (leftHit.collider != null)
            WallDirection = -1;
        else
            WallDirection = 0;
    }
}
