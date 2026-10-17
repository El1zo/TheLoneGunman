using UnityEngine;
using UnityEngine.InputSystem;

public class TurretController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private CapsuleController capsule;

    [Header("Rotation Speed")]
    [SerializeField] private float yawSpeed = 60f;
    [SerializeField] private float pitchSpeed = 40f;

    [Header("Rotation Limits")]
    [SerializeField] private float yawLimit = 35f;
    [SerializeField] private float pitchMin = -15f;
    [SerializeField] private float pitchMax = 20f;

    [Header("Deadzone (per axis)")]
    [SerializeField] private float deadzoneX = 0.25f;
    [SerializeField] private float deadzoneY = 0.15f;

    private float _yaw;
    private float _pitch;
    private InputAction _stickAction;
    private TurretGrab _grabScript;

    private void Start()
    {
        _grabScript = GetComponent<TurretGrab>();
    }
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
        if (_grabScript != null && _grabScript.IsGrabbed) return;
        Vector2 raw = _stickAction.ReadValue<Vector2>();

        float x = Mathf.Abs(raw.x) < deadzoneX ? 0f : raw.x;
        float y = Mathf.Abs(raw.y) < deadzoneY ? 0f : raw.y;
        Vector2 input = new Vector2(x, y);

        _yaw += input.x * yawSpeed * Time.deltaTime;
        _pitch -= input.y * pitchSpeed * Time.deltaTime;

        _yaw = Mathf.Clamp(_yaw, -yawLimit, yawLimit);
        _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);

        // Вращение турели
        if (turretPivot != null)
            turretPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);

          
    }
}