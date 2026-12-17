
using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    [Header("Collision")]
    public BoxCollider2D enemyCollider;
    public LayerMask groundLayer;

    [Header("Settings")]
    public float skinWidth = 0.02f;

    public bool IsGrounded { get; private set; }
    public bool HitWall { get; private set; }

    private void Awake()
    {
        if (enemyCollider == null)
            enemyCollider = GetComponent<BoxCollider2D>();
    }

    public bool CanMove(int direction)
    {
        if (enemyCollider == null)
            return false;

        Bounds bounds = enemyCollider.bounds;

        Vector2 origin = new Vector2(
            direction > 0 ? bounds.max.x : bounds.min.x,
            bounds.center.y
        );

        Vector2 size = new Vector2(
            skinWidth * 2f,
            bounds.size.y * 0.8f
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            origin,
            size,
            0f,
            Vector2.right * direction,
            skinWidth + 0.05f,
            groundLayer
        );

        HitWall = hit.collider != null;

        return !HitWall;
    }

    public void CheckGround()
    {
        if (enemyCollider == null)
            return;

        Bounds bounds = enemyCollider.bounds;

        Vector2 origin = new Vector2(
            bounds.center.x,
            bounds.min.y
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            origin,
            new Vector2(bounds.size.x * 0.8f, skinWidth),
            0f,
            Vector2.down,
            skinWidth + 0.05f,
            groundLayer
        );

        IsGrounded = hit.collider != null;
    }
}
