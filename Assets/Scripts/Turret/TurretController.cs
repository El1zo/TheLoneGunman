using UnityEngine;
using UnityEngine.InputSystem;

public class TurretController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretPivot;

    [Header("Rotation Speed")]
    [SerializeField] private float yawSpeed = 60f;
    [SerializeField] private float pitchSpeed = 40f;

    [Header("Rotation Limits")]
    [SerializeField] private float yawLimit = 45f;
    [SerializeField] private float pitchMin = -18f;
    [SerializeField] private float pitchMax = 25f;

    [Header("Deadzone (per axis)")]
    [SerializeField] private float deadzoneX = 0.35f;  // ↑ жёстче для боковой оси
    [SerializeField] private float deadzoneY = 0.15f;  // ↓ мягче для вертикали

    private float _yaw;
    private float _pitch;
    private InputAction _stickAction;

    private void Awake()
    {
        _stickAction = new InputAction(
            "RightStick",
            InputActionType.Value,
            "<XRController>{RightHand}/primary2DAxis"
        );
        _stickAction.Enable();
    }

    private void OnDestroy()
    {
        _stickAction?.Disable();
        _stickAction?.Dispose();
    }

    private void Update()
    {
        Vector2 raw = _stickAction.ReadValue<Vector2>();

        // Раздельная deadzone по осям
        float x = Mathf.Abs(raw.x) < deadzoneX ? 0f : raw.x;
        float y = Mathf.Abs(raw.y) < deadzoneY ? 0f : raw.y;
        Vector2 input = new Vector2(x, y);

        _yaw += input.x * yawSpeed * Time.deltaTime;
        _pitch -= input.y * pitchSpeed * Time.deltaTime;

        _yaw = Mathf.Clamp(_yaw, -yawLimit, yawLimit);
        _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);

        if (turretPivot != null)
            turretPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }
}