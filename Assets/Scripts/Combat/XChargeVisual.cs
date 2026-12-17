
using UnityEngine;

public class XChargeVisual : MonoBehaviour
{
    [Header("Charge Visual")]
    [SerializeField] private SpriteRenderer chargeRenderer;
    [SerializeField] private Transform chargeTransform;

    [Header("Charge Colors")]
    [SerializeField] private Color level1Color = Color.cyan;
    [SerializeField] private Color level2Color = Color.blue;
    [SerializeField] private Color level3Color = Color.white;

    [Header("Charge Scale")]
    [SerializeField] private float level1Scale = 0.5f;
    [SerializeField] private float level2Scale = 0.8f;
    [SerializeField] private float level3Scale = 1.2f;

    private void Awake()
    {
        if (chargeRenderer != null)
            chargeRenderer.enabled = false;
    }

    public void UpdateCharge(int level, float progress)
    {
        if (chargeRenderer == null)
            return;

        chargeRenderer.enabled = true;

        Color targetColor;
        float targetScale;

        if (level >= 3)
        {
            targetColor = level3Color;
            targetScale = level3Scale;
        }
        else if (level >= 2)
        {
            targetColor = level2Color;
            targetScale = level2Scale;
        }
        else
        {
            targetColor = level1Color;
            targetScale = level1Scale;
        }

        chargeRenderer.color = targetColor;

        float pulse = 1f + Mathf.Sin(Time.time * 12f) * 0.08f;

        chargeTransform.localScale =
            Vector3.one * targetScale * pulse;
    }

    public void ClearCharge()
    {
        if (chargeRenderer != null)
            chargeRenderer.enabled = false;

        if (chargeTransform != null)
            chargeTransform.localScale = Vector3.zero;
    }
}
