
using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float stopDistance = 1.2f;

    [Header("References")]
    [SerializeField] private EnemyAI enemyAI;

    public bool IsChasing { get; private set; }

    private void Awake()
    {
        if (enemyAI == null)
            enemyAI = GetComponent<EnemyAI>();
    }

    private void Update()
    {
        if (enemyAI == null)
            return;

        if (!enemyAI.PlayerDetected ||
            enemyAI.PlayerTarget == null)
        {
            IsChasing = false;
            return;
        }

        ChasePlayer();
    }

    private void ChasePlayer()
    {
        Transform target = enemyAI.PlayerTarget;

        float distance = Vector2.Distance(
            transform.position,
            target.position
        );

        if (distance <= stopDistance)
        {
            IsChasing = false;
            return;
        }

        IsChasing = true;

        int direction = target.position.x > transform.position.x
            ? 1
            : -1;

        transform.position += Vector3.right *
            direction * chaseSpeed * Time.deltaTime;

        Vector3 scale = transform.localScale;

        scale.x = Mathf.Abs(scale.x) * direction;

        transform.localScale = scale;
    }
}
