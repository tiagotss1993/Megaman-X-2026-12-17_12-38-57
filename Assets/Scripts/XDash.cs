using UnityEngine;

public class XDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.22f;

    [Header("Air Dash Settings")]
    [SerializeField, Min(0)] private int airDashMax = 1;

    [SerializeField] private int airDashCount = 0;

    public bool IsDashing { get; private set; }
    public bool IsAirDashing { get; private set; }

    public int AirDashCount => airDashCount;

    public int RemainingAirDashes =>
        Mathf.Max(0, airDashMax - airDashCount);

    private float dashTimer;
    private int dashDirection;

    // =====================================
    // START DASH
    // =====================================

    public void StartDash(int direction, bool grounded)
    {
        if (IsDashing || direction == 0)
            return;

        // Verifica a quantidade de dashes aéreos.
        if (!grounded && airDashCount >= airDashMax)
            return;

        dashDirection = direction;
        dashTimer = dashDuration;

        IsDashing = true;
        IsAirDashing = !grounded;

        // Consome um dash somente no ar.
        if (IsAirDashing)
        {
            airDashCount++;
        }
    }

    // =====================================
    // UPDATE DASH
    // =====================================

    public void UpdateDash(float deltaTime)
    {
        if (!IsDashing)
            return;

        dashTimer -= deltaTime;

        if (dashTimer <= 0f)
        {
            StopDash();
        }
    }

    // =====================================
    // DASH VELOCITY
    // =====================================

    public float GetDashVelocity()
    {
        return dashDirection * dashSpeed;
    }

    // =====================================
    // STOP DASH
    // =====================================

    public void StopDash()
    {
        IsDashing = false;
        IsAirDashing = false;
        dashTimer = 0f;

        // Não reseta o contador de dashes aéreos.
    }

    // =====================================
    // RESET AIR DASH
    // =====================================

    public void ResetAirDash()
    {
        airDashCount = 0;
    }

    // =====================================
    // CAN AIR DASH
    // =====================================

    public bool CanAirDash()
    {
        return !IsDashing && airDashCount < airDashMax;
    }
}