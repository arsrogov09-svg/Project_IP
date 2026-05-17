using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Настройки лабиринта")]
    [SerializeField] private int width = 20;
    [SerializeField] private int height = 20;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private Transform mazeParent;

    [Header("Настройки дверей в тупиках")]
    [SerializeField] private GameObject doorPrefab;  // Префаб двери
    [SerializeField][Range(0, 100)] private float doorSpawnChance = 50f;  // Шанс появления двери в тупике (%)
    [SerializeField] private bool spawnDoorsInAllDeadEnds = false;  // Создавать двери во всех тупиках (игнорирует шанс)
    [SerializeField] private Material doorMaterial;  // Материал для двери (опционально)

    [Header("Настройки платформ")]
    [SerializeField] private GameObject platformPrefab;  // Префаб платформы
    [SerializeField][Range(0, 20)] private int platformCount = 3;  // Количество платформ
    [SerializeField] private float platformHeight = 1f;  // Высота платформы над полом
    [SerializeField] private bool placeInCorners = true;  // Размещать в углах
    [SerializeField] private bool placeInDeadEnds = true;  // Размещать в тупиках
    [SerializeField] private float platformScale = 1.5f;  // Размер платформы

    private Cell[,] grid;
    private List<GameObject> walls = new List<GameObject>();
    private List<GameObject> doors = new List<GameObject>(); // Список для хранения дверей
    private List<GameObject> platforms = new List<GameObject>();

    private void Start()
    {
        if (MazeSettings.Instance != null)
        {
            MazeSettings.Instance.ApplyToMazeGenerator(this);
            MazeSettings.Instance.OnSettingsChanged += OnSettingsChanged;
        }
        GenerateMaze();
        PlaceDoorsInDeadEnds(); // Создаем двери в тупиках
        PlacePlatformsRandomly();
    }
    void OnSettingsChanged()
    {
        if (MazeSettings.Instance != null)
        {
            MazeSettings.Instance.ApplyToMazeGenerator(this);
            Debug.Log("Настройки обновлены!");
        }
    }

    // Методы для изменения настроек извне
    public void SetDoorSpawnChance(float value)
    {
        doorSpawnChance = value;
    }

    public void SetSpawnDoorsInAllDeadEnds(bool value)
    {
        spawnDoorsInAllDeadEnds = value;
    }

    public void SetPlatformCount(int value)
    {
        platformCount = value;
    }
    private void GenerateMaze()
    {
        InitializeGrid();
        CarvePassages(0, 0);
        InstantiateWalls();
    }

    private void InitializeGrid()
    {
        grid = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new Cell();
            }
        }
    }

    private void CarvePassages(int x, int y)
    {
        grid[x, y].visited = true;

        List<Vector2Int> directions = new List<Vector2Int>
        {
            new Vector2Int(1, 0),  // Right
            new Vector2Int(-1, 0), // Left
            new Vector2Int(0, 1),  // Up
            new Vector2Int(0, -1)  // Down
        };

        // Перемешиваем направления
        for (int i = 0; i < directions.Count; i++)
        {
            Vector2Int temp = directions[i];
            int randomIndex = Random.Range(i, directions.Count);
            directions[i] = directions[randomIndex];
            directions[randomIndex] = temp;
        }

        foreach (Vector2Int dir in directions)
        {
            int newX = x + dir.x;
            int newY = y + dir.y;

            if (IsInBounds(newX, newY) && !grid[newX, newY].visited)
            {
                // Убираем стену между текущей и новой ячейкой
                RemoveWall(x, y, dir);
                CarvePassages(newX, newY);
            }
        }
    }

    private void RemoveWall(int x, int y, Vector2Int direction)
    {
        if (direction.x == 1) // Right
        {
            grid[x, y].hasRightWall = false;
            grid[x + 1, y].hasLeftWall = false;
        }
        else if (direction.x == -1) // Left
        {
            grid[x, y].hasLeftWall = false;
            grid[x - 1, y].hasRightWall = false;
        }
        else if (direction.y == 1) // Up
        {
            grid[x, y].hasTopWall = false;
            grid[x, y + 1].hasBottomWall = false;
        }
        else if (direction.y == -1) // Down
        {
            grid[x, y].hasBottomWall = false;
            grid[x, y - 1].hasTopWall = false;
        }
    }

    private void InstantiateWalls()
    {
        ClearExistingWalls();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 cellPos = new Vector3(x * cellSize, 0, y * cellSize);

                // Верхняя стена
                if (grid[x, y].hasTopWall || y == height - 1)
                {
                    CreateWall(cellPos + new Vector3(0, 0, cellSize / 2),
                              new Vector3(cellSize, 5f, 0.1f));
                }

                // Правая стена
                if (grid[x, y].hasRightWall || x == width - 1)
                {
                    CreateWall(cellPos + new Vector3(cellSize / 2, 0, 0),
                              new Vector3(0.1f, 5f, cellSize));
                }

                // Нижняя стена
                if (grid[x, y].hasBottomWall || y == 0)
                {
                    CreateWall(cellPos + new Vector3(0, 0, -cellSize / 2),
                              new Vector3(cellSize, 5f, 0.1f));
                }

                // Левая стена
                if (grid[x, y].hasLeftWall || x == 0)
                {
                    CreateWall(cellPos + new Vector3(-cellSize / 2, 0, 0),
                              new Vector3(0.1f, 3.5f, cellSize));
                }
            }
        }
    }

    private void CreateWall(Vector3 position, Vector3 scale)
    {
        GameObject wall = Instantiate(wallPrefab, position, Quaternion.identity, mazeParent);
        wall.transform.localScale = scale;
        if (wall.GetComponent<Collider>() == null)
        {
            BoxCollider collider = wall.AddComponent<BoxCollider>();
            collider.size = Vector3.one;
        }
        walls.Add(wall);
    }

    /// <summary>
    /// Создает двери в тупиках вместо 4-й стены
    /// </summary>
    private void PlaceDoorsInDeadEnds()
    {
        if (doorPrefab == null)
        {
            Debug.LogWarning("Door prefab not assigned! Doors will not be created.");
            return;
        }

        int doorsCreated = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Пропускаем стартовую позицию
                if (x == 0 && y == 0) continue;

                // Находим отсутствующую стену (проход)
                Vector2Int missingWallDirection = GetMissingWallDirection(x, y);

                // Если это тупик (только одна отсутствующая стена)
                if (missingWallDirection != Vector2Int.zero)
                {
                    // Определяем, создавать ли дверь
                    bool shouldCreateDoor = spawnDoorsInAllDeadEnds ||
                                           (Random.Range(0f, 100f) < doorSpawnChance);

                    if (shouldCreateDoor)
                    {
                        CreateDoorInDeadEnd(x, y, missingWallDirection);
                        doorsCreated++;
                    }
                }
            }
        }

        Debug.Log($"Создано дверей в тупиках: {doorsCreated}");
    }

    /// <summary>
    /// Определяет направление отсутствующей стены (прохода) в ячейке
    /// </summary>
    private Vector2Int GetMissingWallDirection(int x, int y)
    {
        int missingWalls = 0;
        Vector2Int missingDirection = Vector2Int.zero;

        // Проверяем каждую стену
        if (!grid[x, y].hasTopWall && y < height - 1)
        {
            missingWalls++;
            missingDirection = new Vector2Int(0, 1);
        }
        if (!grid[x, y].hasRightWall && x < width - 1)
        {
            missingWalls++;
            missingDirection = new Vector2Int(1, 0);
        }
        if (!grid[x, y].hasBottomWall && y > 0)
        {
            missingWalls++;
            missingDirection = new Vector2Int(0, -1);
        }
        if (!grid[x, y].hasLeftWall && x > 0)
        {
            missingWalls++;
            missingDirection = new Vector2Int(-1, 0);
        }

        // Возвращаем направление только если это тупик (одна отсутствующая стена)
        return missingWalls == 1 ? missingDirection : Vector2Int.zero;
    }

    /// <summary>
    /// Создает дверь в тупике вместо отсутствующей стены
    /// </summary>
    private void CreateDoorInDeadEnd(int x, int y, Vector2Int missingWallDirection)
    {
        Vector3 doorPosition = new Vector3(x * cellSize, 1.5f, y * cellSize);
        Quaternion doorRotation = Quaternion.identity;
        Vector3 doorScale = new Vector3(cellSize * 0.8f, cellSize * 1.2f, 0.2f);

        // Определяем позицию и поворот двери в зависимости от того, какая стена отсутствует
        if (missingWallDirection == Vector2Int.up) // Отсутствует верхняя стена
        {
            doorPosition += new Vector3(0, 0, cellSize / 2);
            doorRotation = Quaternion.Euler(0, 0, 0);
            doorScale = new Vector3(cellSize * 0.8f, 2.5f, 0.1f);
        }
        else if (missingWallDirection == Vector2Int.down) // Отсутствует нижняя стена
        {
            doorPosition += new Vector3(0, 0, -cellSize / 2);
            doorRotation = Quaternion.Euler(0, 0, 0);
            doorScale = new Vector3(cellSize * 0.8f, 2.5f, 0.1f);
        }
        else if (missingWallDirection == Vector2Int.right) // Отсутствует правая стена
        {
            doorPosition += new Vector3(cellSize / 2, 0, 0);
            doorRotation = Quaternion.Euler(0, 90, 0);
            doorScale = new Vector3(cellSize * 0.8f, 2.5f, cellSize * 0.8f);
        }
        else if (missingWallDirection == Vector2Int.left) // Отсутствует левая стена
        {
            doorPosition += new Vector3(-cellSize / 2, 0, 0);
            doorRotation = Quaternion.Euler(0, 90, 0);
            doorScale = new Vector3(cellSize * 0.8f, 2.5f, cellSize * 0.8f);
        }

        // Создаем дверь
        GameObject door = Instantiate(doorPrefab, doorPosition, doorRotation, mazeParent);
        door.transform.localScale = doorScale;

        // Добавляем коллайдер если его нет
        if (door.GetComponent<Collider>() == null)
        {
            BoxCollider collider = door.AddComponent<BoxCollider>();
            collider.size = Vector3.one;
        }

        // Применяем материал если указан
        if (doorMaterial != null)
        {
            Renderer renderer = door.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = doorMaterial;
            }
        }

        doors.Add(door);
        Debug.Log($"Создана дверь в тупике в позиции ({x}, {y}), отсутствующая стена: {missingWallDirection}");
    }

    /// <summary>
    /// Размещает платформы случайным образом в углах и тупиках лабиринта
    /// </summary>
    private void PlacePlatformsRandomly()
    {
        List<Vector2Int> possiblePositions = new List<Vector2Int>();

        // Собираем позиции для платформ
        if (placeInCorners)
        {
            possiblePositions.AddRange(GetCornerPositions());
        }

        if (placeInDeadEnds)
        {
            possiblePositions.AddRange(GetDeadEndPositions());
        }

        // Удаляем дубликаты
        HashSet<Vector2Int> uniquePositions = new HashSet<Vector2Int>(possiblePositions);
        possiblePositions = new List<Vector2Int>(uniquePositions);

        // Удаляем нижний левый угол (0,0)
        possiblePositions.RemoveAll(pos => pos.x == 0 && pos.y == 0);

        // Размещаем платформы
        int platformsToPlace = Mathf.Min(platformCount, possiblePositions.Count);

        for (int i = 0; i < platformsToPlace; i++)
        {
            if (possiblePositions.Count == 0) break;

            int randomIndex = Random.Range(0, possiblePositions.Count);
            Vector2Int platformPos = possiblePositions[randomIndex];
            possiblePositions.RemoveAt(randomIndex);

            CreatePlatform(platformPos.x, platformPos.y);
        }

        Debug.Log($"Размещено платформ: {platformsToPlace} из {platformCount} запрошенных");
    }

    /// <summary>
    /// Получает позиции всех углов лабиринта (кроме нижнего левого)
    /// </summary>
    private List<Vector2Int> GetCornerPositions()
    {
        List<Vector2Int> corners = new List<Vector2Int>();

        // Верхний левый угол
        if (width > 0 && height > 0)
            corners.Add(new Vector2Int(0, height - 1));

        // Верхний правый угол
        if (width > 0 && height > 0)
            corners.Add(new Vector2Int(width - 1, height - 1));

        // Нижний правый угол
        if (width > 0 && height > 0)
            corners.Add(new Vector2Int(width - 1, 0));

        return corners;
    }

    /// <summary>
    /// Находит все тупики в лабиринте (ячейки с тремя стенами)
    /// </summary>
    private List<Vector2Int> GetDeadEndPositions()
    {
        List<Vector2Int> deadEndPositions = new List<Vector2Int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Пропускаем углы, если они уже будут добавлены отдельно
                if (placeInCorners && IsCorner(x, y) && !(x == 0 && y == 0))
                    continue;

                // Считаем количество стен вокруг ячейки
                int wallCount = 0;

                if (grid[x, y].hasTopWall || y == height - 1) wallCount++;
                if (grid[x, y].hasRightWall || x == width - 1) wallCount++;
                if (grid[x, y].hasBottomWall || y == 0) wallCount++;
                if (grid[x, y].hasLeftWall || x == 0) wallCount++;

                // Тупик - ячейка с тремя стенами (один проход)
                if (wallCount >= 3)
                {
                    deadEndPositions.Add(new Vector2Int(x, y));
                }
            }
        }

        return deadEndPositions;
    }

    /// <summary>
    /// Проверяет, является ли ячейка углом
    /// </summary>
    private bool IsCorner(int x, int y)
    {
        return (x == 0 && y == 0) ||           // Нижний левый
               (x == 0 && y == height - 1) ||  // Верхний левый
               (x == width - 1 && y == 0) ||   // Нижний правый
               (x == width - 1 && y == height - 1); // Верхний правый
    }

    /// <summary>
    /// Создает платформу в указанной ячейке
    /// </summary>
    private void CreatePlatform(int x, int y)
    {
        if (platformPrefab == null)
        {
            Debug.LogWarning("Platform prefab not assigned!");
            return;
        }

        // Рассчитываем позицию платформы в центре ячейки
        Vector3 platformPosition = new Vector3(
            x * cellSize,
            platformHeight,
            y * cellSize
        );

        // Создаем платформу
        GameObject platform = Instantiate(platformPrefab, platformPosition, Quaternion.identity, mazeParent);

        // Устанавливаем размер платформы (немного меньше ячейки, чтобы не задевать стены)
        platform.transform.localScale = new Vector3(
            cellSize * 0.8f * platformScale,
            0.3f,
            cellSize * 0.8f * platformScale
        );

        // Добавляем коллайдер, если его нет
        if (platform.GetComponent<Collider>() == null)
        {
            BoxCollider collider = platform.AddComponent<BoxCollider>();
            collider.size = Vector3.one;
        }

        // Добавляем простой скрипт для платформы
        PlatformController controller = platform.AddComponent<PlatformController>();
        controller.Initialize(x, y);

        platforms.Add(platform);

        Debug.Log($"Платформа создана в позиции: ({x}, {y})");
    }

    private void ClearExistingWalls()
    {
        foreach (GameObject wall in walls) Destroy(wall);
        foreach (GameObject door in doors) Destroy(door);
        foreach (GameObject platform in platforms) Destroy(platform);
        walls.Clear();
        doors.Clear();
        platforms.Clear();
    }

    private bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // Для обновления в редакторе
    private void OnValidate()
    {
        if (Application.isPlaying && mazeParent != null)
        {
            GenerateMaze();
            PlaceDoorsInDeadEnds();
            PlacePlatformsRandomly();
        }
    }
}

[System.Serializable]
public class Cell
{
    public bool visited = false;
    public bool hasTopWall = true;
    public bool hasRightWall = true;
    public bool hasBottomWall = true;
    public bool hasLeftWall = true;
}

/// <summary>
/// Простой контроллер для платформы
/// </summary>
public class PlatformController : MonoBehaviour
{
    private int gridX;
    private int gridY;

    public void Initialize(int x, int y)
    {
        gridX = x;
        gridY = y;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Игрок на платформе ({gridX}, {gridY})");
        }
    }
}