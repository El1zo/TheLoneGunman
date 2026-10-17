using UnityEngine;

/// <summary>
/// Turret controller for the B-25 nose gun (Gun_M2).
/// Attach to the Gun_M2 object. Its pivot is the ball-mount centre.
/// Yaw is applied around the local up axis, pitch around the local right axis.
/// Feed SetAim() from your input (VR controller, FutuRift SDK, mouse, etc.).
/// </summary>
public class B25GunController : MonoBehaviour
{
    [Header("Limits (degrees)")]
    public float yawLimit = 35f;      // left / right
    public float pitchUp = 30f;       // up
    public float pitchDown = 25f;     // down

    [Header("Response")]
    public float turnSpeed = 120f;    // deg per second, 0 = instant

    Quaternion _rest;
    float _yaw, _pitch, _targetYaw, _targetPitch;

    void Awake() { _rest = transform.localRotation; }

    /// <param name="yaw">+ = right</param>
    /// <param name="pitch">+ = up</param>
    public void SetAim(float yaw, float pitch)
    {
        _targetYaw = Mathf.Clamp(yaw, -yawLimit, yawLimit);
        _targetPitch = Mathf.Clamp(pitch, -pitchDown, pitchUp);
    }

    /// Aim at a world-space point (e.g. a ray from the player's hand or head).
    public void AimAt(Vector3 worldPoint)
    {
        Transform p = transform.parent;
        Vector3 local = (p ? p.InverseTransformPoint(worldPoint) : worldPoint) - transform.localPosition;
        local = Quaternion.Inverse(_rest) * local;
        float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        float pitch = Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
        SetAim(yaw, pitch);
    }

    void Update()
    {
        if (turnSpeed <= 0f) { _yaw = _targetYaw; _pitch = _targetPitch; }
        else
        {
            _yaw = Mathf.MoveTowards(_yaw, _targetYaw, turnSpeed * Time.deltaTime);
            _pitch = Mathf.MoveTowards(_pitch, _targetPitch, turnSpeed * Time.deltaTime);
        }
        transform.localRotation = _rest * Quaternion.Euler(-_pitch, _yaw, 0f);
    }
}
