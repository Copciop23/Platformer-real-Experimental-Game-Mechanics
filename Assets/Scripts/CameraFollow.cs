using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1f, -10f);
    [Range(0f, 1f)]
    public float smoothTime = 0.2f;
    public bool followY = true;

    public bool useBounds = false;
    public Vector2 minPosition;
    public Vector2 maxPosition;

    private Vector3 currentVelocity;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        if (!followY)
            targetPosition.y = transform.position.y;

        Vector3 newPosition = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime
        );

        if (useBounds)
        {
            newPosition.x = Mathf.Clamp(newPosition.x, minPosition.x, maxPosition.x);
            newPosition.y = Mathf.Clamp(newPosition.y, minPosition.y, maxPosition.y);
        }

        newPosition.z = transform.position.z;
        transform.position = newPosition;
    }

    void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3(
            (minPosition.x + maxPosition.x) * 0.5f,
            (minPosition.y + maxPosition.y) * 0.5f,
            0f
        );
        Vector3 size = new Vector3(
            Mathf.Abs(maxPosition.x - minPosition.x),
            Mathf.Abs(maxPosition.y - minPosition.y),
            0f
        );
        Gizmos.DrawWireCube(center, size);
    }
}