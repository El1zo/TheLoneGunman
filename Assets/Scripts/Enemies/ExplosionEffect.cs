using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    [SerializeField] private float expandSpeed = 10f;
    [SerializeField] private float lifetime = 0.5f;
    [SerializeField] private Color color = new Color(1f, 0.5f, 0f, 1f); // Оранжевый

    private float _timer;
    private Renderer _renderer;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            _renderer.material.color = color;
        }
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        // Расширяем сферу
        float scale = Mathf.Lerp(0f, 3f, _timer / lifetime);
        transform.localScale = new Vector3(scale, scale, scale);

        // Делаем прозрачной к концу
        if (_renderer != null)
        {
            Color c = color;
            c.a = Mathf.Lerp(1f, 0f, _timer / lifetime);
            _renderer.material.color = c;
        }

        if (_timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}