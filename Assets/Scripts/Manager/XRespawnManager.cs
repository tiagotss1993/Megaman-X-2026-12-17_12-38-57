
using System.Collections;
using UnityEngine;

public class XRespawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XHealth playerHealth;
    [SerializeField] private XMovement movement;
    [SerializeField] private XDamageController damageController;
    [SerializeField] private XStateMachine stateMachine;
    [SerializeField] private Transform spawnPoint;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 2f;

    private bool respawning;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<XHealth>();

        if (movement == null)
            movement = GetComponent<XMovement>();

        if (damageController == null)
            damageController = GetComponent<XDamageController>();

        if (stateMachine == null)
            stateMachine = GetComponent<XStateMachine>();
    }

    private void Update()
    {
        if (playerHealth == null || respawning)
            return;

        if (playerHealth.IsDead)
            StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        respawning = true;

        Debug.Log("GAME OVER");

        yield return new WaitForSeconds(respawnDelay);

        if (spawnPoint != null)
            transform.position = spawnPoint.position;

        playerHealth.ResetHealth();

        movement.SetVelocity(Vector2.zero);

        if (damageController != null)
            damageController.ResetDamageState();

        stateMachine.ChangeState(XState.Idle);

        Debug.Log("X RESPAWNED");

        respawning = false;
    }
}
