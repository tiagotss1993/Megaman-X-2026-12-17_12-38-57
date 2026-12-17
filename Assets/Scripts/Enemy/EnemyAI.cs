
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private LayerMask playerLayer;

    public bool PlayerDetected { get; private set; }
    public Transform PlayerTarget { get; private set; }

    private void Update()
    {
        DetectPlayer();
    }

    private void DetectPlayer()
    {
        Collider2D player = Physics2D.OverlapCircle(
            transform.position,
            detectionRange,
            playerLayer
        );

        PlayerDetected = player != null;
        PlayerTarget = player != null ? player.transform : null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
