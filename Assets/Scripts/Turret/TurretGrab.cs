using UnityEngine;
using UnityEngine.InputSystem;

public class TurretGrab : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform pivot;
    [SerializeField] private Transform rightHand;
    [SerializeField] private Transform grabPoint; // Точка на пулемете, за которую беремся

    [Header("Settings")]
    [SerializeField] private float grabDistance = 2.0f;
    [SerializeField] private float sensitivity = 150f;
    [SerializeField] private float yawLimit = 35f;
    [SerializeField] private float pitchMin = -15f;
    [SerializeField] private float pitchMax = 20f;

    [Header("Auto-Release")]
    [SerializeField] private float maxStretchDistance = 0.4f;

    private InputAction _gripAction;
    private bool _isGrabbed;

    // ТЕПЕРЬ МЫ ХРАНИМ ЛОКАЛЬНУЮ ПОЗИЦИЮ
    private Vector3 _grabStartHandLocalPos;
    private float _grabStartYaw;
    private float _grabStartPitch;

    public bool IsGrabbed => _isGrabbed;

    private void Awake()
    {
        _gripAction = new InputAction("RightGrip", InputActionType.Button, "<XRController>{RightHand}/gripPressed");
        _gripAction.Enable();
    }

    private void OnDestroy() => _gripAction?.Disable();

    private void Update()
    {
        if (rightHand == null || pivot == null) return;

        bool isGripPressed = _gripAction.ReadValue<float>() > 0.5f;

        if (isGripPressed && !_isGrabbed)
        {
            float dist = Vector3.Distance(rightHand.position, pivot.position);
            if (dist < grabDistance)
            {
                _isGrabbed = true;
                if (HapticManager.Instance != null) HapticManager.Instance.PlayGrabTurret();

                // Запоминаем позицию руки ОТНОСИТЕЛЬНО кабины (pivot.parent)
                _grabStartHandLocalPos = pivot.parent.InverseTransformPoint(rightHand.position);

                Vector3 currentEuler = pivot.localEulerAngles;
                _grabStartPitch = currentEuler.x > 180 ? currentEuler.x - 360 : currentEuler.x;
                _grabStartYaw = currentEuler.y > 180 ? currentEuler.y - 360 : currentEuler.y;
            }
        }
        else if (!isGripPressed && _isGrabbed)
        {
            _isGrabbed = false;
        }

        if (_isGrabbed)
        {
            // Проверка на отрыв руки (Auto-Release)
            if (grabPoint != null)
            {
                if (Vector3.Distance(rightHand.position, grabPoint.position) > maxStretchDistance)
                {
                    _isGrabbed = false;
                    return;
                }
            }

            // Считаем текущую позицию руки ОТНОСИТЕЛЬНО кабины
            Vector3 currentHandLocalPos = pivot.parent.InverseTransformPoint(rightHand.position);

            // Дельта теперь считается в локальном пространстве кабины. 
            // Если кабина наклонилась, а рука нет - дельта будет 0.
            Vector3 localDelta = currentHandLocalPos - _grabStartHandLocalPos;

            float targetYaw = _grabStartYaw - (localDelta.x * sensitivity);
            float targetPitch = _grabStartPitch + (localDelta.y * sensitivity);

            targetYaw = Mathf.Clamp(targetYaw, -yawLimit, yawLimit);
            targetPitch = Mathf.Clamp(targetPitch, pitchMin, pitchMax);

            pivot.localRotation = Quaternion.Euler(targetPitch, targetYaw, 0f);
        }
    }
}