using UnityEngine;

/// <summary>
/// Smoothly follows the player with a fixed high-angle offset, keeping the
/// full street traverse in frame (Act 1 runs 60m along X). Self-resolves the
/// target via the Player tag on Awake, matching the other Act 1 systems.
/// Render-pipeline agnostic (transform only).
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 12f, -10f);
    public float smoothTime = 0.25f;

    private Vector3 velocity = Vector3.zero;

    void Awake()
    {
        if (target == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
