
using UnityEngine;

public class XDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.22f;

    public bool IsDashing { get; private set; }
    public bool IsAirDashing { get; private set; }

    private float dashTimer;
    private int dashDirection;
    private bool airDashUsed;

    public void StartDash(int direction, bool grounded)
    {
        if (IsDashing || direction == 0)
            return;

        // Only one air dash before landing.
        if (!grounded && airDashUsed)
            return;

        dashDirection = direction;
        dashTimer = dashDuration;
        IsDashing = true;
        IsAirDashing = !grounded;

        if (IsAirDashing)
            airDashUsed = true;
    }

    public void UpdateDash(float deltaTime)
    {
        if (!IsDashing)
            return;

        dashTimer -= deltaTime;

        if (dashTimer <= 0f)
            StopDash();
    }

    public float GetDashVelocity()
    {
        return dashDirection * dashSpeed;
    }

    public void StopDash()
    {
        IsDashing = false;
        IsAirDashing = false;
        dashTimer = 0f;
    }

    public void ResetAirDash()
    {
        airDashUsed = false;
    }
}
