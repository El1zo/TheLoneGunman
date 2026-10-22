using UnityEngine;
using UnityEngine.Events;

public class CabinHealth : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSound;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Damage Effects")]
    [SerializeField] private float damageShakeAmount = 10f; // Сила тряски кабины

    [Header("References")]
    [SerializeField] private CapsuleController capsule;

    [Header("Events")]
    public UnityEvent OnDamaged;
    public UnityEvent OnDestroyed;

    private float _currentHealth;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => maxHealth;
    private float _nextCriticalHapticTime = 0f;
    private void Start()
    {
        _currentHealth = maxHealth;
    }

    public void PlayDamageSound()
    {
        if (audioSource != null && damageSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f); // Немного меняем тон для реализма
            audioSource.PlayOneShot(damageSound, 1f);
        }
    }
    public void TakeDamage(float amount)
    {
        if (_currentHealth <= 0) return;

        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0);

        Debug.Log($"[CabinHealth] Получен урон: {amount}. Осталось: {_currentHealth}/{maxHealth}");

        // 1. Обычный паттерн получения урона
        if (HapticManager.Instance != null)
            HapticManager.Instance.PlayTakeDamage();

        // 2. Проверка на критические повреждения (ХП меньше 30%)
        if (_currentHealth <= maxHealth * 0.3f && _currentHealth > 0)
        {
            if (Time.time > _nextCriticalHapticTime)
            {
                if (HapticManager.Instance != null)
                    HapticManager.Instance.PlayCriticalDamage(); // Вызываем наш 2-секундный эффект

                _nextCriticalHapticTime = Time.time + 15f; // Кулдаун 15 секунд, чтобы не спамило
            }
        }

        // Физический отклик: толчок капсулы
        if (capsule != null)
        {
            capsule.AddRecoil(Random.Range(-damageShakeAmount, damageShakeAmount));
        }

        OnDamaged?.Invoke();

        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound, 1f);
        }

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("[CabinHealth] Кабина уничтожена!");
        OnDestroyed?.Invoke();
        // Здесь позже будет логика окончания игры (Game Over)
    }
}