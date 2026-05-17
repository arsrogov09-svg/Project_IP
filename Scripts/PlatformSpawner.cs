using UnityEngine;
using System.Collections.Generic;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    [SerializeField] private GameObject deathPlatformPrefab;  // Префаб платформы
    [SerializeField] private float spawnRadius = 10f;         // Радиус спавна
    [SerializeField] private int numberOfPlatforms = 5;       // Количество платформ
    [SerializeField] private float minDistanceBetweenPlatforms = 2f; // Мин. расстояние между платформами
    [SerializeField] private float minDistanceFromPlayer = 3f; // Мин. расстояние от игрока

    [Header("Настройки цвета")]
    [SerializeField] private Color platformColor = Color.green;
    [SerializeField] private bool randomizeColor = false;     // Случайный оттенок зеленого

    [Header("Обновление")]
    [SerializeField] private bool respawnOnStart = true;      // Спавнить при старте
    [SerializeField] private float respawnTime = 0f;          // Время респавна (0 = не респавнить)

    private Transform player;
    private List<GameObject> spawnedPlatforms = new List<GameObject>();
    private float nextRespawnTime;

    private void Start()
    {
        // Находим игрока
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
        {
            Debug.LogError("Игрок не найден! Убедитесь, что у игрока тег 'Player'");
            return;
        }

        if (respawnOnStart)
        {
            SpawnPlatforms();
        }
    }

    private void Update()
    {
        // Автоматический респавн через определенное время
        if (respawnTime > 0 && Time.time >= nextRespawnTime)
        {
            RespawnPlatforms();
            nextRespawnTime = Time.time + respawnTime;
        }
    }

    public void SpawnPlatforms()
    {
        // Удаляем старые платформы
        ClearPlatforms();

        // Спавним новые
        for (int i = 0; i < numberOfPlatforms; i++)
        {
            Vector3 spawnPosition = GetValidSpawnPosition();
            if (spawnPosition != Vector3.zero)
            {
                GameObject platform = Instantiate(deathPlatformPrefab, spawnPosition, Quaternion.identity, transform);

                // Настраиваем цвет
                SetupPlatformColor(platform);

                spawnedPlatforms.Add(platform);
            }
        }

        Debug.Log($"Создано {spawnedPlatforms.Count} платформ");
    }

    private Vector3 GetValidSpawnPosition()
    {
        int maxAttempts = 50; // Максимальное количество попыток
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            // Случайная позиция в радиусе
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = new Vector3(
                transform.position.x + randomCircle.x,
                transform.position.y,
                transform.position.z + randomCircle.y
            );

            // Проверяем расстояние до игрока
            if (Vector3.Distance(spawnPos, player.position) < minDistanceFromPlayer)
            {
                attempts++;
                continue;
            }

            // Проверяем расстояние до других платформ
            bool tooClose = false;
            foreach (var platform in spawnedPlatforms)
            {
                if (platform != null && Vector3.Distance(spawnPos, platform.transform.position) < minDistanceBetweenPlatforms)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
            {
                return spawnPos;
            }

            attempts++;
        }

        Debug.LogWarning("Не удалось найти свободное место для платформы");
        return Vector3.zero;
    }

    private void SetupPlatformColor(GameObject platform)
    {
        // Получаем или добавляем компонент Renderer
        Renderer renderer = platform.GetComponent<Renderer>();
        if (renderer != null)
        {
            if (randomizeColor)
            {
                // Случайный оттенок зеленого
                float hue = Random.Range(0.3f, 0.4f); // Зеленый диапазон
                float saturation = Random.Range(0.8f, 1f);
                float value = Random.Range(0.8f, 1f);

                Color randomGreen = Color.HSVToRGB(hue, saturation, value);
                renderer.material.color = randomGreen;
            }
            else
            {
                renderer.material.color = platformColor;
            }
        }
    }

    public void RespawnPlatforms()
    {
        ClearPlatforms();
        SpawnPlatforms();
    }

    public void ClearPlatforms()
    {
        foreach (var platform in spawnedPlatforms)
        {
            if (platform != null)
                Destroy(platform);
        }
        spawnedPlatforms.Clear();
    }

    // Визуализация радиуса в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistanceFromPlayer);
    }
}