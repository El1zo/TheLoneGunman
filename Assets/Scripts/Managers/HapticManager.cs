using UnityEngine;
using Bhaptics.SDK2;

public class HapticManager : MonoBehaviour
{
    public static HapticManager Instance;

    private void Awake()
    {
        // Делаем менеджер удобным синглтоном
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // --- Базовые события (одиночные) ---
    public void PlayGunFire() => BhapticsLibrary.Play("gunfire", 0, 1, 1, 0, 0);

    public void PlayTakeDamage()
    {
        // Рандомно выбираем один из двух ивентов урона
        string damageId = Random.Range(0, 2) == 0 ? "takedamage" : "takedamage2";
        BhapticsLibrary.Play(damageId, 0, 1, 1, 0, 0);
    }

    public void PlayEnemyExplosion() => BhapticsLibrary.Play("enemyexplosion", 0, 1, 1, 0, 0);
    public void PlayGrabTurret() => BhapticsLibrary.Play("grabturret", 0, 1, 1, 0, 0);
    public void PlayDefeat() => BhapticsLibrary.Play("defeat", 0, 1, 1, 0, 0);

    // --- Зацикленные события (Турбулентность) ---
    // Было StartCapsuleMovement, стало PlayCapsuleMovement (одиночный вызов)
    // Переименовали для логики игры
    public void PlayCriticalDamage()
    {
        Debug.Log("[Haptics] Критические повреждения самолета!");
        BhapticsLibrary.Play("capsulemovement", 0, 1, 1, 0, 0);
    }

    public void StopAllHaptics()
    {
        BhapticsLibrary.StopAll(); // Останавливает все вибрации (нужно для экрана смерти)
    }
}