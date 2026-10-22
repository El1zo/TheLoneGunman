using UnityEngine;

public class CloudFade : MonoBehaviour
{
    [Header("Fade Settings")]
    [Tooltip("С какого расстояния по Z начинать растворять облако")]
    [SerializeField] private float fadeStartDistance = 150f;

    [Tooltip("На каком расстоянии облако станет полностью прозрачным (должно быть меньше Reset Distance)")]
    [SerializeField] private float fadeEndDistance = 250f;

    private Renderer _renderer;
    private Material _material;
    private float _maxAlpha = 1f;
    private Transform _player;

    private void Start()
    {
        _renderer = GetComponentInChildren<Renderer>();
        if (_renderer != null)
        {
            // Создаем уникальную копию материала для каждого облака
            _material = _renderer.material;

            // Запоминаем изначальную прозрачность (работает и для URP, и для обычных шейдеров)
            if (_material.HasProperty("_BaseColor"))
                _maxAlpha = _material.GetColor("_BaseColor").a;
            else if (_material.HasProperty("_Color"))
                _maxAlpha = _material.GetColor("_Color").a;
        }

        _player = Camera.main != null ? Camera.main.transform : null;
    }

    private void Update()
    {
        if (_player == null || _material == null) return;

        // Считаем расстояние по оси Z (так как облака летят по Z)
        float distanceZ = Mathf.Abs(transform.position.z - _player.position.z);

        if (distanceZ > fadeStartDistance)
        {
            // Вычисляем, насколько сильно нужно растворить облако
            float t = (distanceZ - fadeStartDistance) / (fadeEndDistance - fadeStartDistance);
            float currentAlpha = Mathf.Lerp(_maxAlpha, 0f, t);

            // Применяем прозрачность
            if (_material.HasProperty("_BaseColor"))
            {
                Color c = _material.GetColor("_BaseColor");
                c.a = currentAlpha;
                _material.SetColor("_BaseColor", c);
            }
            else if (_material.HasProperty("_Color"))
            {
                Color c = _material.GetColor("_Color");
                c.a = currentAlpha;
                _material.SetColor("_Color", c);
            }
        }
        else
        {
            // Возвращаем полную видимость, если облако близко
            if (_material.HasProperty("_BaseColor"))
            {
                Color c = _material.GetColor("_BaseColor");
                c.a = _maxAlpha;
                _material.SetColor("_BaseColor", c);
            }
            else if (_material.HasProperty("_Color"))
            {
                Color c = _material.GetColor("_Color");
                c.a = _maxAlpha;
                _material.SetColor("_Color", c);
            }
        }
    }
}