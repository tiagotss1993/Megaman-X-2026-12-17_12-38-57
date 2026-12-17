
using UnityEngine;

[RequireComponent(typeof(XMovement))]
[RequireComponent(typeof(XHealth))]
public class XDamageController : MonoBehaviour
{
    [Header("Knockback")]
    [SerializeField] private float knockbackHorizontal = 7f;
    [SerializeField] private float knockbackVertical = 5f;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.08f;

    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private XMovement movement;
    private XStateMachine stateMachine;
    private XHealth health;

    private float invulnerabilityTimer;
    private float blinkTimer;


    public bool IsInvulnerable => invulnerabilityTimer > 0f;

    private void Awake()
    {
        movement = GetComponent<XMovement>();
        stateMachine = GetComponent<XStateMachine>();
        health = GetComponent<XHealth>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        UpdateInvulnerability();
    }

    public void ReceiveDamage(int damage, Vector2 sourcePosition)
    {
        if (IsInvulnerable || health.IsDead)
            return;

        health.TakeDamage(damage);

        //if (health.IsDead)
        //{
        //    if (stateMachine != null)
        //        stateMachine.ChangeState(XState.Dead);

        //    return;
        //}

        if (stateMachine != null)
            stateMachine.ChangeState(XState.Hurt);

        if (health.IsDead)
            return;

        int direction =
            transform.position.x < sourcePosition.x ? -1 : 1;

        movement.SetVelocity(new Vector2(
            direction * knockbackHorizontal,
            knockbackVertical
        ));

        invulnerabilityTimer = invulnerabilityDuration;
        blinkTimer = 0f;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }

    private void UpdateInvulnerability()
    {
        if (!IsInvulnerable)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;

            return;
        }

        invulnerabilityTimer -= Time.deltaTime;
        blinkTimer += Time.deltaTime;

        if (blinkTimer >= blinkInterval)
        {
            blinkTimer = 0f;

            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;
        }

        if (invulnerabilityTimer <= 0f)
        {
            invulnerabilityTimer = 0f;

            if (spriteRenderer != null)
                spriteRenderer.enabled = true;
        }
    }

    private void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            ReceiveDamage(
                2,
                transform.position + Vector3.right
            );
        }
    }

    public void ResetDamageState()
    {
        invulnerabilityTimer = 0f;
        blinkTimer = 0f;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }

}
