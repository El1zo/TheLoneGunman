using UnityEngine;
using UnityEngine.InputSystem;

public class GunFire : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private Material tracerMaterial;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shotSound;

    [Header("References")]
    [SerializeField] private Transform muzzlePoint;     // Точка вылета (конец ствола)
    [SerializeField] private CapsuleController capsule; // Для отдачи

    [Header("Fire Settings")]
    [SerializeField] private float fireRate = 10f;      // Выстрелов в секунду
    [SerializeField] private float maxDistance = 100f;  // Дальность луча

    [Header("Recoil")]
    [SerializeField] private float recoilKick = 2f;     // Сила отдачи (градусы)

    [Header("Tracer (Визуал)")]
    [SerializeField] private float tracerDuration = 0.05f;
    [SerializeField] private Color tracerColor = Color.yellow;

    private InputAction _triggerAction;
    private float _nextFireTime;
    private LineRenderer _lineRenderer;

    private void Awake()
    {
        _triggerAction = new InputAction(
            "RightTrigger",
            InputActionType.Button,
            "<XRController>{RightHand}/trigger"
        );
        _triggerAction.Enable();

        // Создаём LineRenderer для трассера
        _lineRenderer = gameObject.AddComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.02f;
        _lineRenderer.endWidth = 0.01f;
        _lineRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Additive"));
        _lineRenderer.startColor = tracerColor;
        _lineRenderer.endColor = tracerColor;
        _lineRenderer.enabled = false;
    }

    private void OnDestroy()
    {
        _triggerAction?.Disable();
        _triggerAction?.Dispose();
    }

    private void Update()
    {
        // Если нажат триггер и прошло достаточно времени с прошлого выстрела
        if (_triggerAction.IsPressed() && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + (1f / fireRate);
            Fire();
        }
    }

    private void Fire()
    {
        if (audioSource != null && shotSound != null)
        {
            // Случайный питч (высота звука), чтобы очередь не звучала монотонно
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(shotSound, 0.5f); // 0.5f - громкость
        }
        if (muzzlePoint == null) return;

        Vector3 start = muzzlePoint.position;
        Vector3 direction = muzzlePoint.forward;
        Vector3 end = start;

        // Луч (Raycast)
        if (Physics.Raycast(start, direction, out RaycastHit hit, maxDistance))
        {
            end = hit.point;
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(25f); // 20 урона за выстрел
            }
            Debug.Log($"[GunFire] Попадание в {hit.collider.name}");
            // Позже здесь будет урон врагу
        }
        else
        {
            end = start + direction * maxDistance;
        }
        if (HapticManager.Instance != null) HapticManager.Instance.PlayGunFire();
        // Визуал трассера
        StartCoroutine(ShowTracer(start, end));

        // Отдача кабины
        if (capsule != null)
        {
            capsule.AddRecoil(recoilKick);
        }
    }

    private System.Collections.IEnumerator ShowTracer(Vector3 start, Vector3 end)
    {
        _lineRenderer.SetPosition(0, start);
        _lineRenderer.SetPosition(1, end);
        _lineRenderer.enabled = true;
        yield return new WaitForSeconds(tracerDuration);
        _lineRenderer.enabled = false;
    }
}