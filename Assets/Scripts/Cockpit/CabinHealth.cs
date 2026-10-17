using UnityEngine;
using UnityEngine.Events;

public class CabinHealth : MonoBehaviour
{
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

    private void Start()
    {
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (_currentHealth <= 0) return;

        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0);

        Debug.Log($"[CabinHealth] Получен урон: {amount}. Осталось: {_currentHealth}/{maxHealth}");

        // Физический отклик: толчок капсулы
        if (capsule != null)
        {
            // Можно добавить рандомный толчок (пока просто используем отдачу)
            capsule.AddRecoil(Random.Range(-damageShakeAmount, damageShakeAmount));
        }

        OnDamaged?.Invoke();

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