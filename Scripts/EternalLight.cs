using UnityEngine;

public class EternalLight : MonoBehaviour
{
    [Header("Основные настройки")]
    [SerializeField] private float baseIntensity = 1f;
    [SerializeField] private bool ignoreTimeScale = true;
    [SerializeField] private bool surviveSceneLoad = true;

    [Header("Эффекты (опционально)")]
    [SerializeField] private bool pulsate = false;
    [SerializeField] private float pulsateSpeed = 1f;
    [SerializeField] private float pulsateAmount = 0.2f;

    private Light lightSource;
    private float originalIntensity;

    void Awake()
    {
        lightSource = GetComponent<Light>();

        if (lightSource == null)
        {
            lightSource = gameObject.AddComponent<Light>();
        }

        originalIntensity = baseIntensity;

        // Делаем объект неуничтожаемым при загрузке новой сцены
        if (surviveSceneLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        if (lightSource != null)
        {
            lightSource.intensity = baseIntensity;
            lightSource.enabled = true;
        }
    }

    void Update()
    {
        if (lightSource == null) return;

        // Принудительно включаем свет каждый кадр
        lightSource.enabled = true;

        // Опциональный эффект пульсации
        if (pulsate)
        {
            float time = ignoreTimeScale ? Time.unscaledTime : Time.time;
            float pulseFactor = 1f + Mathf.Sin(time * pulsateSpeed) * pulsateAmount;
            lightSource.intensity = originalIntensity * pulseFactor;
        }
    }

    // Защита от выключения через другие скрипты
    void OnEnable()
    {
        if (lightSource != null)
        {
            lightSource.enabled = true;
        }
    }
}