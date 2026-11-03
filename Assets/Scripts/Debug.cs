using UnityEngine;

public class CapsuleCompensator : MonoBehaviour
{
    [Header("Перетащи сюда")]
    public Transform capsulePivot;
    public Transform mainCamera;

    [Header("Настройки")]
    public float smoothSpeed = 15f;

    private Vector3 _initialXRLocalPos;
    private float _headHeight = 1.36f;
    private float _logTimer = 0f;
    private float _initialDistance;

    void Start()
    {
        _initialXRLocalPos = transform.localPosition;

        if (mainCamera != null)
        {
            _headHeight = Vector3.Distance(transform.position, mainCamera.position);
            if (_headHeight < 0.5f) _headHeight = 1.36f;

            // Запоминаем изначальное расстояние до пулемета (найди его через FindObjectOfType, если нужно, или просто посмотри в инспекторе)
            // Для теста мы просто замеряем расстояние от камеры до объекта, который назовем TurretPivot.
        }
    }

    void LateUpdate()
    {
        if (capsulePivot == null || mainCamera == null) return;

        float pitch = capsulePivot.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;
        float rad = pitch * Mathf.Deg2Rad;

        float physicalShiftZ = _headHeight * Mathf.Sin(rad);
        float physicalShiftY = _headHeight * (1f - Mathf.Cos(rad));

        Vector3 targetPos = _initialXRLocalPos;
        targetPos.z -= physicalShiftZ;
        targetPos.y += physicalShiftY;

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * smoothSpeed);

        // --- ДИАГНОСТИКА (выводим в консоль раз в секунду) ---
        _logTimer += Time.deltaTime;
        if (_logTimer > 1f)
        {
            _logTimer = 0f;
            // Найдем пулемет по имени (если он называется иначе, измени строку)
            GameObject turret = GameObject.Find("TurretPivot");
            if (turret != null)
            {
                float dist = Vector3.Distance(mainCamera.position, turret.transform.position);
                Debug.Log($"<color=yellow>Угол капсулы: {pitch:F1} | Расстояние до пулемета: {dist:F3} м</color>");
            }
        }
    }
}