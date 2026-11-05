using UnityEngine;

public class CabinHealthLights : MonoBehaviour
{
    [Header("Ссылки")]
    public CabinHealth cabinHealth;

    [Header("Лампочки (3D объекты)")]
    public GameObject lightGreen;
    public GameObject lightYellow;
    public GameObject lightRed;

    [Header("Настройки мигания")]
    public float blinkSpeed = 5f;

    [Header("Сила свечения")]
    public float emissionIntensity = 4f; // Насколько ярко будут гореть лампы

    // Кэшируем материалы для всех трех лампочек
    private Material _greenMaterial;
    private Material _yellowMaterial;
    private Material _redMaterial;

    private float _timer = 0f;

    void Start()
    {
        // Получаем уникальные копии материалов, чтобы менять свечение только у этих ламп
        if (lightGreen != null) _greenMaterial = lightGreen.GetComponent<Renderer>().material;
        if (lightYellow != null) _yellowMaterial = lightYellow.GetComponent<Renderer>().material;
        if (lightRed != null) _redMaterial = lightRed.GetComponent<Renderer>().material;
    }

    void Update()
    {
        if (cabinHealth == null) return;

        float hpPercent = cabinHealth.CurrentHealth / cabinHealth.MaxHealth;

        if (hpPercent > 0.5f)
        {
            // Больше 50%: Горят все три
            SetLightEmission(_greenMaterial, Color.green, true);
            SetLightEmission(_yellowMaterial, Color.yellow, true);
            SetLightEmission(_redMaterial, Color.red, true);
        }
        else if (hpPercent <= 0.5f && hpPercent > 0.2f)
        {
            // От 50% до 20%: Зеленая гаснет, желтая и красная горят
            SetLightEmission(_greenMaterial, Color.green, false);
            SetLightEmission(_yellowMaterial, Color.yellow, true);
            SetLightEmission(_redMaterial, Color.red, true);
        }
        else
        {
            // Меньше 20%: Желтая гаснет, красная мигает
            SetLightEmission(_greenMaterial, Color.green, false);
            SetLightEmission(_yellowMaterial, Color.yellow, false);

            _timer += Time.deltaTime * blinkSpeed;
            bool isOn = Mathf.Sin(_timer) > 0;
            SetLightEmission(_redMaterial, Color.red, isOn);
        }
    }

    // Универсальный метод для управления свечением любой лампочки
    private void SetLightEmission(Material mat, Color baseColor, bool isOn)
    {
        if (mat == null) return;

        if (isOn)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", baseColor * emissionIntensity);
        }
        else
        {
            mat.DisableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
        }
    }
}