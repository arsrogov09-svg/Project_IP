using UnityEngine;
using System;

public class MazeSettings : MonoBehaviour
{
    public static MazeSettings Instance { get; private set; }

    [Header("Настройки дверей")]
    [Range(0, 100)] public float doorSpawnChance = 50f;
    public bool spawnDoorsInAllDeadEnds = false;

    [Header("Настройки платформ")]
    [Range(0, 20)] public int platformCount = 3;

    public event Action OnSettingsChanged;

    void Awake()
    {
        // Singleton - объект будет жить между сценами
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("DoorSpawnChance", doorSpawnChance);
        PlayerPrefs.SetInt("SpawnDoorsInAllDeadEnds", spawnDoorsInAllDeadEnds ? 1 : 0);
        PlayerPrefs.SetInt("PlatformCount", platformCount);
        PlayerPrefs.Save();

        OnSettingsChanged?.Invoke();
        Debug.Log($"Настройки сохранены: Двери={doorSpawnChance}%, Платформы={platformCount}");
    }

    public void LoadSettings()
    {
        doorSpawnChance = PlayerPrefs.GetFloat("DoorSpawnChance", 50f);
        spawnDoorsInAllDeadEnds = PlayerPrefs.GetInt("SpawnDoorsInAllDeadEnds", 0) == 1;
        platformCount = PlayerPrefs.GetInt("PlatformCount", 3);

        Debug.Log($"Настройки загружены: Двери={doorSpawnChance}%, Платформы={platformCount}");
    }

    public void ApplyToMazeGenerator(MazeGenerator generator)
    {
        if (generator != null)
        {
            generator.SetDoorSpawnChance(doorSpawnChance);
            generator.SetSpawnDoorsInAllDeadEnds(spawnDoorsInAllDeadEnds);
            generator.SetPlatformCount(platformCount);
            Debug.Log("Настройки применены к MazeGenerator");
        }
    }
}