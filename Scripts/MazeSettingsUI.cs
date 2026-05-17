using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class MazeSettingsUI : MonoBehaviour
{
    [Header("Общие настройки")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Ссылки на менеджеры настроек")]
    [SerializeField] private MazeSettings mazeSettings;

    [Header("UI элементы - Настройки лабиринта (Двери)")]
    [SerializeField] private Slider doorChanceSlider;
    [SerializeField] private TextMeshProUGUI doorChanceText;
    [SerializeField] private Toggle spawnAllDeadEndsToggle;

    [Header("UI элементы - Настройки лабиринта (Платформы)")]
    [SerializeField] private Slider platformCountSlider;
    [SerializeField] private TextMeshProUGUI platformCountText;

    [Header("UI элементы - Настройки математической двери")]
    [SerializeField] private TMP_Dropdown operationDropdown;
    [SerializeField] private Slider minNumberSlider;
    [SerializeField] private TextMeshProUGUI minNumberText;
    [SerializeField] private Slider maxNumberSlider;
    [SerializeField] private TextMeshProUGUI maxNumberText;
    [SerializeField] private Toggle useNegativeNumbersToggle;
    [SerializeField] private Slider numberOfTasksSlider;
    [SerializeField] private TextMeshProUGUI numberOfTasksText;

    [Header("Кнопки")]
    [SerializeField] private Button saveButton;

    [Header("Настройки по умолчанию - Лабиринт")]
    [SerializeField] private float defaultDoorChance = 50f;
    [SerializeField] private bool defaultSpawnAllDeadEnds = false;
    [SerializeField] private int defaultPlatformCount = 3;

    [Header("Настройки по умолчанию - Математическая дверь")]
    [SerializeField] private int defaultOperationIndex = 4; // Смешанные операции
    [SerializeField] private int defaultMinNumber = 1;
    [SerializeField] private int defaultMaxNumber = 10;
    [SerializeField] private bool defaultUseNegativeNumbers = false;
    [SerializeField] private int defaultNumberOfTasks = 3;

    void Start()
    {
        InitializeMazeSettings();
        InitializeUI();
        LoadAllSettings();
    }

    void InitializeMazeSettings()
    {
        if (mazeSettings == null)
        {
            mazeSettings = FindObjectOfType<MazeSettings>();

            if (mazeSettings == null)
            {
                GameObject settingsGO = new GameObject("MazeSettings");
                mazeSettings = settingsGO.AddComponent<MazeSettings>();
            }
        }
    }

    void InitializeUI()
    {
        // ========== НАСТРОЙКИ ЛАБИРИНТА ==========
        if (doorChanceSlider != null)
        {
            doorChanceSlider.onValueChanged.AddListener(OnDoorChanceChanged);
            doorChanceSlider.wholeNumbers = true;
            doorChanceSlider.minValue = 0;
            doorChanceSlider.maxValue = 100;
        }

        if (spawnAllDeadEndsToggle != null)
            spawnAllDeadEndsToggle.onValueChanged.AddListener(OnSpawnAllDeadEndsChanged);

        if (platformCountSlider != null)
        {
            platformCountSlider.onValueChanged.AddListener(OnPlatformCountChanged);
            platformCountSlider.wholeNumbers = true;
            platformCountSlider.minValue = 0;
            platformCountSlider.maxValue = 20;
        }

        // ========== НАСТРОЙКИ МАТЕМАТИЧЕСКОЙ ДВЕРИ ==========
        if (operationDropdown != null)
        {
            operationDropdown.ClearOptions();
            operationDropdown.AddOptions(new List<string>
            {
                "Сложение",
                "Вычитание",
                "Умножение",
                "Деление",
                "Смешанные операции"
            });
            operationDropdown.onValueChanged.AddListener(OnOperationChanged);
        }

        if (minNumberSlider != null)
        {
            minNumberSlider.onValueChanged.AddListener(OnMinNumberChanged);
            minNumberSlider.wholeNumbers = true;
            minNumberSlider.minValue = -20;
            minNumberSlider.maxValue = 20;
        }

        if (maxNumberSlider != null)
        {
            maxNumberSlider.onValueChanged.AddListener(OnMaxNumberChanged);
            maxNumberSlider.wholeNumbers = true;
            maxNumberSlider.minValue = 1;
            maxNumberSlider.maxValue = 50;
        }

        if (useNegativeNumbersToggle != null)
            useNegativeNumbersToggle.onValueChanged.AddListener(OnUseNegativeNumbersChanged);

        if (numberOfTasksSlider != null)
        {
            numberOfTasksSlider.onValueChanged.AddListener(OnNumberOfTasksChanged);
            numberOfTasksSlider.wholeNumbers = true;
            numberOfTasksSlider.minValue = 1;
            numberOfTasksSlider.maxValue = 10;
        }

        // ========== КНОПКИ ==========
        if (saveButton != null)
            saveButton.onClick.AddListener(SaveAllSettings);
    }

    void LoadAllSettings()
    {
        LoadMazeSettings();
        LoadMathDoorSettings();
    }

    void LoadMazeSettings()
    {
        if (mazeSettings == null) return;

        if (doorChanceSlider != null)
            doorChanceSlider.value = mazeSettings.doorSpawnChance;

        if (spawnAllDeadEndsToggle != null)
            spawnAllDeadEndsToggle.isOn = mazeSettings.spawnDoorsInAllDeadEnds;

        if (platformCountSlider != null)
            platformCountSlider.value = mazeSettings.platformCount;

        UpdateMazeTexts();
    }

    void LoadMathDoorSettings()
    {
        // Загружаем настройки из PlayerPrefs
        int operationIndex = PlayerPrefs.GetInt("MathDoor_Operation", defaultOperationIndex);
        int minNumber = PlayerPrefs.GetInt("MathDoor_MinNumber", defaultMinNumber);
        int maxNumber = PlayerPrefs.GetInt("MathDoor_MaxNumber", defaultMaxNumber);
        bool useNegative = PlayerPrefs.GetInt("MathDoor_UseNegative", defaultUseNegativeNumbers ? 1 : 0) == 1;
        int tasksCount = PlayerPrefs.GetInt("MathDoor_TasksCount", defaultNumberOfTasks);

        // Обновляем UI
        if (operationDropdown != null) operationDropdown.value = operationIndex;
        if (minNumberSlider != null) minNumberSlider.value = minNumber;
        if (maxNumberSlider != null) maxNumberSlider.value = maxNumber;
        if (useNegativeNumbersToggle != null) useNegativeNumbersToggle.isOn = useNegative;
        if (numberOfTasksSlider != null) numberOfTasksSlider.value = tasksCount;

        UpdateMathDoorTexts();
    }

    void UpdateMazeTexts()
    {
        if (doorChanceText != null && mazeSettings != null)
            doorChanceText.text = $"Шанс появления двери: {mazeSettings.doorSpawnChance}%";

        if (platformCountText != null && mazeSettings != null)
            platformCountText.text = $"Количество платформ: {mazeSettings.platformCount}";
    }

    void UpdateMathDoorTexts()
    {
        if (minNumberText != null && minNumberSlider != null)
            minNumberText.text = $"Мин. число: {Mathf.RoundToInt(minNumberSlider.value)}";

        if (maxNumberText != null && maxNumberSlider != null)
            maxNumberText.text = $"Макс. число: {Mathf.RoundToInt(maxNumberSlider.value)}";

        if (numberOfTasksText != null && numberOfTasksSlider != null)
            numberOfTasksText.text = $"Количество задач: {Mathf.RoundToInt(numberOfTasksSlider.value)}";
    }

    // ========== ОБРАБОТЧИКИ ИЗМЕНЕНИЙ ЛАБИРИНТА ==========
    void OnDoorChanceChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        if (mazeSettings != null)
            mazeSettings.doorSpawnChance = intValue;
        if (doorChanceText != null)
            doorChanceText.text = $"Шанс появления двери: {intValue}%";
    }

    void OnSpawnAllDeadEndsChanged(bool value)
    {
        if (mazeSettings != null)
            mazeSettings.spawnDoorsInAllDeadEnds = value;
    }

    void OnPlatformCountChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        if (mazeSettings != null)
            mazeSettings.platformCount = intValue;
        if (platformCountText != null)
            platformCountText.text = $"Количество платформ: {intValue}";
    }

    // ========== ОБРАБОТЧИКИ ИЗМЕНЕНИЙ МАТЕМАТИЧЕСКОЙ ДВЕРИ ==========
    void OnOperationChanged(int value)
    {
        // Для смешанных операций (индекс 4) блокируем настройки чисел
        bool isMixed = value == 4;
        if (minNumberSlider != null)
            minNumberSlider.interactable = !isMixed;
        if (maxNumberSlider != null)
            maxNumberSlider.interactable = !isMixed;
        if (useNegativeNumbersToggle != null)
            useNegativeNumbersToggle.interactable = !isMixed;
    }

    string GetOperationName(int value)
    {
        switch (value)
        {
            case 0: return "Сложение";
            case 1: return "Вычитание";
            case 2: return "Умножение";
            case 3: return "Деление";
            case 4: return "Смешанные";
            default: return "Неизвестно";
        }
    }

    void OnMinNumberChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        if (minNumberText != null)
            minNumberText.text = $"Мин. число: {intValue}";

        if (maxNumberSlider != null && intValue >= maxNumberSlider.value)
        {
            maxNumberSlider.value = intValue + 1;
        }
    }

    void OnMaxNumberChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        if (maxNumberText != null)
            maxNumberText.text = $"Макс. число: {intValue}";

        if (minNumberSlider != null && intValue <= minNumberSlider.value)
        {
            minNumberSlider.value = intValue - 1;
        }
    }

    void OnUseNegativeNumbersChanged(bool value)
    {
        if (value)
        {
            if (minNumberSlider != null)
                minNumberSlider.minValue = -20;
        }
        else
        {
            if (minNumberSlider != null)
                minNumberSlider.minValue = 1;
            if (minNumberSlider != null && minNumberSlider.value < 1)
                minNumberSlider.value = 1;
        }
    }

    void OnNumberOfTasksChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        if (numberOfTasksText != null)
            numberOfTasksText.text = $"Количество задач: {intValue}";
    }

    // ========== СОХРАНЕНИЕ ==========
    public void SaveAllSettings()
    {
        SaveMazeSettings();
        SaveMathDoorSettings();
        StartCoroutine(ShowSaveConfirmation());
    }

    void SaveMazeSettings()
    {
        if (mazeSettings != null)
        {
            mazeSettings.SaveSettings();
        }
    }

    void SaveMathDoorSettings()
    {
        // Сохраняем операцию
        if (operationDropdown != null)
        {
            int value = operationDropdown.value;
            PlayerPrefs.SetInt("MathDoor_Operation", value);
        }

        // Сохраняем минимальное число
        if (minNumberSlider != null)
        {
            int value = Mathf.RoundToInt(minNumberSlider.value);
            PlayerPrefs.SetInt("MathDoor_MinNumber", value);
        }

        // Сохраняем максимальное число
        if (maxNumberSlider != null)
        {
            int value = Mathf.RoundToInt(maxNumberSlider.value);
            PlayerPrefs.SetInt("MathDoor_MaxNumber", value);
        }

        // Сохраняем использование отрицательных чисел
        if (useNegativeNumbersToggle != null)
        {
            int value = useNegativeNumbersToggle.isOn ? 1 : 0;
            PlayerPrefs.SetInt("MathDoor_UseNegative", value);
        }

        // Сохраняем количество задач
        if (numberOfTasksSlider != null)
        {
            int value = Mathf.RoundToInt(numberOfTasksSlider.value);
            PlayerPrefs.SetInt("MathDoor_TasksCount", value);
        }

        PlayerPrefs.Save();
    }

    IEnumerator ShowSaveConfirmation()
    {
        if (saveButton != null)
        {
            Color originalColor = saveButton.image.color;
            saveButton.image.color = Color.green;
            yield return new WaitForSecondsRealtime(0.5f);
            saveButton.image.color = originalColor;
        }
    }
}