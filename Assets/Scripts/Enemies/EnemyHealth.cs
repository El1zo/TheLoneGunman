using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip explosionSound;

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private GameObject explosionEffect; // Сюда потом кинем партикл взрыва

    private float _currentHealth;

    private void Start()
    {
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        _currentHealth -= amount;
        Debug.Log($"[Enemy] Получен урон {amount}. Осталось: {_currentHealth}");

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("[Enemy] Уничтожен!");

        // Спавн взрыва (если прикрепили)
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        if (explosionSound != null)
        {
            GameObject soundObj = new GameObject("TempExplosionSound");
            soundObj.transform.position = transform.position;

            AudioSource aSource = soundObj.AddComponent<AudioSource>();
            aSource.clip = explosionSound;
            aSource.spatialBlend = 1f; // 3D звук

            // --- ВОТ ЭТИ НАСТРОЙКИ СДЕЛАЮТ ЕГО ГРОМКИМ ---
            aSource.minDistance = 15f;  // Звук не будет затухать в радиусе 15 метров
            aSource.maxDistance = 300f; // Звук слышно на всей карте
            aSource.rolloffMode = AudioRolloffMode.Linear; // Плавное затухание, а не резкое
            aSource.volume = 1f;        // Максимальная громкость

            aSource.Play();
            Destroy(soundObj, 3f);
        }
        if (HapticManager.Instance != null) HapticManager.Instance.PlayEnemyExplosion();
        // Удаляем врага
        Destroy(gameObject);
    }
}