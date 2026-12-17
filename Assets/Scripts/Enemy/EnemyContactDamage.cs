
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private int contactDamage = 2;

    private void OnCollisionStay2D(Collision2D collision)
    {
        XDamageController playerDamage =
            collision.gameObject.GetComponent<XDamageController>();

        if (playerDamage == null)
        {
            playerDamage =
                collision.gameObject.GetComponentInParent<XDamageController>();
        }

        if (playerDamage == null)
            return;

        playerDamage.ReceiveDamage(
            contactDamage,
            transform.position
        );
    }
}
