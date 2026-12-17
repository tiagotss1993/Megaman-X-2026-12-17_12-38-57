
using UnityEngine;
using System.Collections;

public class XBuster : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XController controller;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Normal Shot")]
    [SerializeField] private float fireCooldown = 0.25f;
    [SerializeField] private int maxProjectiles = 3;

    [Header("Charge Settings")]
    [SerializeField] private float chargeLevel2Time = 0.8f;
    [SerializeField] private float chargeLevel3Time = 1.8f;

    [Header("Projectile Settings")]
    [SerializeField] private float projectileSpeed = 14f;
    [SerializeField] private float projectileLifetime = 2f;

    [Header("Visual Effects")]
    [SerializeField] private XChargeVisual chargeVisual;
    [SerializeField] private ParticleSystem muzzleEffect;

    private float nextFireTime;
    private float chargeTimer;
    private XHealth health;

    private bool isCharging;
    private int activeProjectiles;

    private void Awake()
    {
        health = GetComponent<XHealth>();
        if (controller == null)
            controller = GetComponent<XController>();
    }

    private void Update()
    {
        if (health != null && health.IsDead)
        {
            isCharging = false;

            if (chargeVisual != null)
                chargeVisual.ClearCharge();

            return;
        }

        if (Input.GetKeyDown(KeyCode.Z))
            StartCharging();

        if (isCharging && Input.GetKey(KeyCode.Z))
            UpdateCharging();

        if (isCharging && Input.GetKeyUp(KeyCode.Z))
            ReleaseCharge();
    }

    private void StartCharging()
    {
        isCharging = true;
        chargeTimer = 0f;

        if (chargeVisual != null)
            chargeVisual.UpdateCharge(1, 0f);
    }

    private void UpdateCharging()
    {
        chargeTimer += Time.deltaTime;

        int level = 1;

        if (chargeTimer >= chargeLevel3Time)
            level = 3;
        else if (chargeTimer >= chargeLevel2Time)
            level = 2;

        if (chargeVisual != null)
            chargeVisual.UpdateCharge(level, chargeTimer);
    }

    private void ReleaseCharge()
    {
        isCharging = false;

        int level = 1;

        if (chargeTimer >= chargeLevel3Time)
            level = 3;
        else if (chargeTimer >= chargeLevel2Time)
            level = 2;

        if (chargeVisual != null)
            chargeVisual.ClearCharge();

        Fire(level);

        chargeTimer = 0f;
    }

    private void Fire(int level)
    {
        if (Time.time < nextFireTime)
            return;

        if (activeProjectiles >= maxProjectiles)
            return;

        if (projectilePrefab == null || firePoint == null)
            return;

        if (controller == null)
            return;

        nextFireTime = Time.time + fireCooldown;

        int direction = controller.FacingDirection;

        int damage;
        float speed;
        float scale;

        switch (level)
        {
            case 3:
                damage = 5;
                speed = 18f;
                scale = 2.2f;
                break;

            case 2:
                damage = 3;
                speed = 16f;
                scale = 1.5f;
                break;

            default:
                damage = 1;
                speed = projectileSpeed;
                scale = 1f;
                break;
        }

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        if (muzzleEffect != null)
        {
            muzzleEffect.Play();
        }

        XProjectile projectileScript =
            projectile.GetComponent<XProjectile>();

        if (projectileScript == null)
        {
            Destroy(projectile);
            return;
        }

        projectileScript.Initialize(
            Vector2.right * direction,
            damage,
            speed,
            projectileLifetime,
            scale
        );

        activeProjectiles++;

        StartCoroutine(ReleaseProjectileSlot(projectile));
    }

    private IEnumerator ReleaseProjectileSlot(
        GameObject projectile)
    {
        yield return new WaitUntil(
            () => projectile == null
        );

        activeProjectiles--;
    }
}
