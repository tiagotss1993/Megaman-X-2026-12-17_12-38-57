
using UnityEngine;

public class XCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);

    [Header("Look Ahead")]
    [SerializeField] private float lookAheadDistance = 2f;
    [SerializeField] private float lookAheadSpeed = 3f;

    [Header("Camera Bounds")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Camera cam;
    private float lookDirection = 1f;
    private float currentLookAhead;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        float horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput != 0)
            lookDirection = Mathf.Sign(horizontalInput);

        float targetLookAhead = lookDirection * lookAheadDistance;

        currentLookAhead = Mathf.Lerp(
            currentLookAhead,
            targetLookAhead,
            lookAheadSpeed * Time.deltaTime
        );

        Vector3 desiredPosition = target.position + offset;
        desiredPosition.x += currentLookAhead;

        if (useBounds && cam != null)
            desiredPosition = ClampPosition(desiredPosition);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    private Vector3 ClampPosition(Vector3 position)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        position.x = Mathf.Clamp(
            position.x,
            minBounds.x + halfWidth,
            maxBounds.x - halfWidth
        );

        position.y = Mathf.Clamp(
            position.y,
            minBounds.y + halfHeight,
            maxBounds.y - halfHeight
        );

        return position;
    }
}
