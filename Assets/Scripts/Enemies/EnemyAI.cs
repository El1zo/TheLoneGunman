using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    private enum State { Approach, Combat }
    private State _currentState = State.Approach;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float turnSpeed = 5f;
    [SerializeField] private float combatDistance = 40f;

    [Header("Strafe (Качание)")]
    [SerializeField] private float strafeSpeed = 1.0f;
    [SerializeField] private float strafeRange = 2.5f;

    [Header("Combat & Damage")]
    [SerializeField] private float fireRate = 3.0f;      // Пауза между залпами
    [SerializeField] private float damageAmount = 10f;   // Урон ЗА ЗАЛП
    [SerializeField] private Vector3 aimOffset = new Vector3(0, 0.4f, 0); // Смещение вверх (в кабину)

    [Header("Burst (Залп)")]
    [SerializeField] private int burstCount = 4;         // Сколько лучей в залпе
    [SerializeField] private float burstDelay = 0.08f;   // Задержка между лучами в залпе

    [Header("Tracer")]
    [SerializeField] private float tracerDuration = 0.1f;

    // ВОТ ЭТО ПОЛЕ МЫ ДОБАВИЛИ
    [Header("Visuals")]
    [SerializeField] private Material enemyLaserMaterial;

    private Transform _target;
    private LineRenderer _lineRenderer;
    private float _nextFireTime;
    private Vector3 _combatCenter;
    private float _strafeTime;

    public void SetTarget(Transform newTarget)
    {
        _target = newTarget;

        _lineRenderer = gameObject.AddComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.1f;
        _lineRenderer.endWidth = 0.02f;

        // ИСПОЛЬЗУЕМ МАТЕРИАЛ ИЗ ИНСПЕКТОРА
        if (enemyLaserMaterial != null)
        {
            _lineRenderer.material = enemyLaserMaterial;
        }
        else
        {
            // Если материал не привязан, используем дефолтный (чтобы не было розового)
            _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            Color hdrRed = Color.red * 5f;
            _lineRenderer.startColor = hdrRed;
            _lineRenderer.endColor = hdrRed;
        }

        _lineRenderer.enabled = false;
    }

    private void Update()
    {
        if (_target == null) return;

        // Целимся в камеру + смещение вверх (чтобы стрелять в корпус самолета, а не в глаза)
        Vector3 rawTarget = Camera.main != null ? Camera.main.transform.position : _target.position;
        Vector3 aimPoint = rawTarget + aimOffset;

        Vector3 directionToPlayer = (aimPoint - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(directionToPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);

        if (_currentState == State.Approach)
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, _target.position) <= combatDistance)
            {
                _currentState = State.Combat;
                _combatCenter = transform.position;
            }
        }
        else if (_currentState == State.Combat)
        {
            _strafeTime += Time.deltaTime;
            Vector3 rightDir = Vector3.Cross(Vector3.up, directionToPlayer).normalized;
            float offset = Mathf.Sin(_strafeTime * strafeSpeed) * strafeRange;

            Vector3 desiredPos = _combatCenter + (rightDir * offset);
            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * 3f);

            if (Time.time >= _nextFireTime)
            {
                _nextFireTime = Time.time + fireRate;
                StartCoroutine(FireBurst(aimPoint));
            }
        }
    }

    private IEnumerator FireBurst(Vector3 targetPos)
    {
        var cabinHealth = FindObjectOfType<CabinHealth>();

        // 1. Наносим урон ОДИН раз за залп
        if (cabinHealth != null)
        {
            cabinHealth.TakeDamage(damageAmount);
        }

        // 2. Рисуем лучи и играем звук 3 раза
        for (int i = 0; i < burstCount; i++)
        {
            Vector3 startPos = transform.position;
            Vector3 randomOffset = Random.insideUnitSphere * 1.2f;
            Vector3 randomizedTarget = targetPos + randomOffset;

            Vector3 dir = (randomizedTarget - startPos).normalized;
            Vector3 endPos = startPos + dir * 100f;

            if (Physics.Raycast(startPos, dir, out RaycastHit hit, 100f))
            {
                endPos = hit.point;
            }

            // Показываем луч
            _lineRenderer.SetPosition(0, startPos);
            _lineRenderer.SetPosition(1, endPos);
            _lineRenderer.enabled = true;

            // ИГРАЕМ ЗВУК ПОПАДАНИЯ ПО КАБИНЕ ЗДЕСЬ
            if (cabinHealth != null)
            {
                cabinHealth.PlayDamageSound();
            }

            yield return new WaitForSeconds(0.05f);
            _lineRenderer.enabled = false;

            yield return new WaitForSeconds(burstDelay);
        }
    }

    public void SetStats(float speed, float fireRate, float damage)
    {
        moveSpeed = speed;
        this.fireRate = fireRate;
        damageAmount = damage;
    }
}