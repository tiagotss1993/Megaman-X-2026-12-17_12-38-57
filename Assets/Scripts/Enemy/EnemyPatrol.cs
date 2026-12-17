
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Detection")]
    [SerializeField] private float groundCheckDistance = 0.7f;
    [SerializeField] private float wallCheckDistance = 0.4f;

    [SerializeField] private LayerMask groundLayer;

    [Header("References")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private EnemyChase enemyChase;

    private int direction = -1;

    private void Awake()
    {
        if (enemyAI == null)
            enemyAI = GetComponent<EnemyAI>();

        if (enemyChase == null)
            enemyChase = GetComponent<EnemyChase>();
    }

    private void Update()
    {
        if (enemyAI != null && enemyAI.PlayerDetected)
            return;

        if (enemyChase != null && enemyChase.IsChasing)
            return;

        CheckEnvironment();

        transform.Translate(
            Vector2.right * direction *
            moveSpeed * Time.deltaTime
        );
    }

    private void CheckEnvironment()
    {
        bool groundAhead = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        bool wallAhead = Physics2D.Raycast(
            wallCheck.position,
            Vector2.right * direction,
            wallCheckDistance,
            groundLayer
        );

        if (!groundAhead || wallAhead)
        {
            ChangeDirection();
        }
    }

    private void ChangeDirection()
    {
        direction *= -1;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawRay(
                groundCheck.position,
                Vector2.down * groundCheckDistance
            );
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawRay(
                wallCheck.position,
                Vector2.right * direction * wallCheckDistance
            );
        }
    }
}
