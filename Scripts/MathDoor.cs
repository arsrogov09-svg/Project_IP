using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class MathDoor : MonoBehaviour
{
    [Header("Настройки двери")]
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private GameObject doorModel;

    [Header("Настройки математических задач")]
    [SerializeField] private MathOperation operation = MathOperation.Random;
    [SerializeField] private int minNumber = 1;
    [SerializeField] private int maxNumber = 10;
    [SerializeField] private bool useNegativeNumbers = false;
    [SerializeField] private int numberOfTasks = 3;

    [Header("Настройки отображения на двери")]
    [SerializeField] private TextMeshPro taskText;
    [SerializeField] private TextMeshPro inputText;
    [SerializeField] private TextMeshPro progressText;
    [SerializeField] private GameObject inputFieldVisual;

    [Header("Настройки зеркального отображения")]
    [SerializeField] private bool mirrorTextOnBack = true;
    [SerializeField] private float backTextOffset = 0.1f;

    [Header("Цветовые индикаторы")]
    [SerializeField] private Material doorMaterial;
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color wrongColor = Color.red;
    [SerializeField] private float blinkDuration = 0.2f;

    [Header("Эффекты")]
    [SerializeField] private ParticleSystem disappearEffect;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip wrongSound;
    [SerializeField] private AudioClip completeSound;


    public enum MathOperation
    {
        Addition,
        Subtraction,
        Multiplication,
        Division,
        Random,
        Mixed
    }

    private class MathTask
    {
        public int num1;
        public int num2;
        public MathOperation operation;
        public float answer;
        public string taskString;

        public MathTask(int n1, int n2, MathOperation op, float ans, string str)
        {
            num1 = n1;
            num2 = n2;
            operation = op;
            answer = ans;
            taskString = str;
        }
    }

    private List<MathTask> tasks = new List<MathTask>();
    private int currentTaskIndex = 0;
    private string currentInput = "";
    private bool isVisible = true;
    private bool playerInRange = false;
    private bool isCompleted = false;

    private Renderer doorRenderer;
    private Collider doorCollider;
    private AudioSource audioSource;
    private Color originalColor;

    // Зеркальные элементы (теперь они хранятся, но не создаются заново)
    private TextMeshPro taskTextBack;
    private TextMeshPro inputTextBack;
    private TextMeshPro progressTextBack;

    private void Start()
    {
        Debug.Log("MathDoor Start");

        // Загружаем настройки из PlayerPrefs
        LoadSettingsFromPlayerPrefs();

        // Получаем компоненты
        if (doorModel == null)
            doorModel = gameObject;

        doorRenderer = doorModel.GetComponent<Renderer>();
        doorCollider = doorModel.GetComponent<Collider>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (doorRenderer != null)
        {
            originalColor = doorRenderer.material.color;
        }

        // Создаем текстовые элементы если их нет
        SetupTextElements();

        // Создаем зеркальные элементы ТОЛЬКО если нужно и их еще нет
        if (mirrorTextOnBack && ShouldCreateMirrorElements())
        {
            SetupMirrorTextElements();
        }
        else if (!mirrorTextOnBack)
        {
            // Если зеркальное отображение отключено, удаляем существующие зеркальные элементы
            DestroyMirrorElements();
        }

        // Генерируем задачи
        GenerateTasks();

        // Отображаем первую задачу
        DisplayCurrentTask();

        Debug.Log($"Всего задач: {tasks.Count}");
    }
    void LoadSettingsFromPlayerPrefs()
    {
        int operationIndex = PlayerPrefs.GetInt("MathDoor_Operation", (int)operation);
        int minNumber = PlayerPrefs.GetInt("MathDoor_MinNumber", this.minNumber);
        int maxNumber = PlayerPrefs.GetInt("MathDoor_MaxNumber", this.maxNumber);
        bool useNegative = PlayerPrefs.GetInt("MathDoor_UseNegative", this.useNegativeNumbers ? 1 : 0) == 1;
        int tasksCount = PlayerPrefs.GetInt("MathDoor_TasksCount", this.numberOfTasks);

        operation = (MathOperation)operationIndex;
        this.minNumber = minNumber;
        this.maxNumber = maxNumber;
        this.useNegativeNumbers = useNegative;
        this.numberOfTasks = tasksCount;

        Debug.Log($"Настройки загружены: Операция={operation}, Числа={minNumber}-{maxNumber}, Отрицательные={useNegative}, Задач={tasksCount}");
    }

    private bool ShouldCreateMirrorElements()
    {
        // Проверяем, есть ли уже зеркальные элементы
        return taskTextBack == null && inputTextBack == null &&
               (numberOfTasks <= 1 || progressTextBack == null);
    }

    private void DestroyMirrorElements()
    {
        // Ищем и удаляем существующие зеркальные элементы
        Transform[] children = GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
        {
            if (child.name.EndsWith("_Back"))
            {
                Destroy(child.gameObject);
            }
        }

        taskTextBack = null;
        inputTextBack = null;
        progressTextBack = null;
    }

    private void SetupTextElements()
    {
        // Создаем текст задачи если его нет (передняя сторона)
        if (taskText == null)
        {
            GameObject taskObj = new GameObject("TaskText");
            taskObj.transform.SetParent(doorModel.transform);
            taskObj.transform.localPosition = new Vector3(0, 0f, 0.1f);
            taskObj.transform.localRotation = Quaternion.Euler(0, 180, 0);
            taskObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            taskText = taskObj.AddComponent<TextMeshPro>();
            taskText.alignment = TextAlignmentOptions.Center;
            taskText.fontSize = 12;
            taskText.color = Color.white;
            taskText.fontStyle = FontStyles.Bold;
        }

        // Создаем текст ввода если его нет (передняя сторона)
        if (inputText == null)
        {
            GameObject inputObj = new GameObject("InputText");
            inputObj.transform.SetParent(doorModel.transform);
            inputObj.transform.localPosition = new Vector3(0, 0.1f, 0.1f);
            inputObj.transform.localRotation = Quaternion.Euler(0, 180, 0);
            inputObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            inputText = inputObj.AddComponent<TextMeshPro>();
            inputText.alignment = TextAlignmentOptions.Center;
            inputText.fontSize = 6;
            inputText.color = Color.yellow;
        }

        // Создаем текст прогресса если его нет (передняя сторона)
        if (progressText == null && numberOfTasks > 1)
        {
            GameObject progressObj = new GameObject("ProgressText");
            progressObj.transform.SetParent(doorModel.transform);
            progressObj.transform.localPosition = new Vector3(0, 0.3f, 0.1f);
            progressObj.transform.localRotation = Quaternion.Euler(0, 180, 0);
            progressObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            progressText = progressObj.AddComponent<TextMeshPro>();
            progressText.alignment = TextAlignmentOptions.Center;
            progressText.fontSize = 16;
            progressText.color = Color.cyan;
        }

        // Создаем визуальное поле ввода если его нет (передняя сторона)
        if (inputFieldVisual == null)
        {
            GameObject visualObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visualObj.name = "InputFieldVisual";
            visualObj.transform.SetParent(doorModel.transform);
            visualObj.transform.localPosition = new Vector3(0, -0.1f, 0.0f);
            visualObj.transform.localScale = new Vector3(1.25f, 1f, 0.1f);

            Renderer visualRenderer = visualObj.GetComponent<Renderer>();
            visualRenderer.material.color = new Color(0, 0, 0, 0.5f);
            visualRenderer.material.renderQueue = 3000; // Чтобы было поверх других объектов

            Destroy(visualObj.GetComponent<Collider>());

            inputFieldVisual = visualObj;
        }
    }

    private void SetupMirrorTextElements()
    {
        // Удаляем старые зеркальные элементы если они есть
        DestroyMirrorElements();

        // Получаем толщину двери
        float doorThickness = doorModel.transform.localScale.z;
        float backZPosition = -doorThickness / 2 - backTextOffset;

        // Создаем текст задачи на задней стороне
        GameObject taskBackObj = new GameObject("TaskText_Back");
        taskBackObj.transform.SetParent(doorModel.transform);
        taskBackObj.transform.localPosition = new Vector3(0, 0f, -0.1f);
        taskBackObj.transform.localRotation = Quaternion.Euler(0, 0, 0);
        taskBackObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

        taskTextBack = taskBackObj.AddComponent<TextMeshPro>();
        taskTextBack.alignment = TextAlignmentOptions.Center;
        taskTextBack.fontSize = 12;
        taskTextBack.color = Color.white;
        taskTextBack.fontStyle = FontStyles.Bold;

        // Создаем текст ввода на задней стороне
        GameObject inputBackObj = new GameObject("InputText_Back");
        inputBackObj.transform.SetParent(doorModel.transform);
        inputBackObj.transform.localPosition = new Vector3(0, 0.1f, -0.1f);
        inputBackObj.transform.localRotation = Quaternion.Euler(0, 0, 0);
        inputBackObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

        inputTextBack = inputBackObj.AddComponent<TextMeshPro>();
        inputTextBack.alignment = TextAlignmentOptions.Center;
        inputTextBack.fontSize = 6;
        inputTextBack.color = Color.yellow;

        // Создаем текст прогресса на задней стороне
        if (numberOfTasks > 1)
        {
            GameObject progressBackObj = new GameObject("ProgressText_Back");
            progressBackObj.transform.SetParent(doorModel.transform);
            progressBackObj.transform.localPosition = new Vector3(0, 0.3f, -0.075f);
            progressBackObj.transform.localRotation = Quaternion.Euler(0, 0, 0);
            progressBackObj.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

            progressTextBack = progressBackObj.AddComponent<TextMeshPro>();
            progressTextBack.alignment = TextAlignmentOptions.Center;
            progressTextBack.fontSize = 16;
            progressTextBack.color = Color.cyan;
        }
    }

    private void GenerateTasks()
    {
        tasks.Clear();

        for (int i = 0; i < numberOfTasks; i++)
        {
            MathOperation currentOp = operation;

            if (operation == MathOperation.Random)
            {
                currentOp = (MathOperation)Random.Range(0, 4);
            }
            else if (operation == MathOperation.Mixed)
            {
                currentOp = (MathOperation)Random.Range(0, 4);
            }

            int num1 = Random.Range(minNumber, maxNumber + 1);
            int num2 = Random.Range(minNumber, maxNumber + 1);

            if (currentOp == MathOperation.Subtraction && num1 < num2 && !useNegativeNumbers)
            {
                int temp = num1;
                num1 = num2;
                num2 = temp;
            }

            if (currentOp == MathOperation.Division)
            {
                num2 = Random.Range(1, maxNumber + 1);
                num1 = num2 * Random.Range(minNumber, maxNumber / num2 + 1);
            }

            float answer = 0;
            string taskString = "";

            switch (currentOp)
            {
                case MathOperation.Addition:
                    answer = num1 + num2;
                    taskString = $"{num1} + {num2} = ?";
                    break;

                case MathOperation.Subtraction:
                    answer = num1 - num2;
                    taskString = $"{num1} - {num2} = ?";
                    break;

                case MathOperation.Multiplication:
                    answer = num1 * num2;
                    taskString = $"{num1} × {num2} = ?";
                    break;

                case MathOperation.Division:
                    answer = (float)num1 / num2;
                    taskString = $"{num1} ÷ {num2} = ?";
                    break;
            }

            tasks.Add(new MathTask(num1, num2, currentOp, answer, taskString));
        }
    }

    private void DisplayCurrentTask()
    {
        if (currentTaskIndex < tasks.Count)
        {
            MathTask task = tasks[currentTaskIndex];

            // Обновляем передние надписи
            if (taskText != null)
                taskText.text = task.taskString;

            if (progressText != null && numberOfTasks > 1)
                progressText.text = $"Задача {currentTaskIndex + 1}/{numberOfTasks}";

            // Обновляем задние надписи (только если они существуют)
            if (taskTextBack != null)
                taskTextBack.text = task.taskString;

            if (progressTextBack != null && numberOfTasks > 1)
                progressTextBack.text = $"Задача {currentTaskIndex + 1}/{numberOfTasks}";

            currentInput = "";
            UpdateInputDisplay("");
        }
    }

    private void UpdateInputDisplay(string text)
    {
        string displayText = text + (text.Length > 0 ? "_" : " Введите ответ...");

        // Обновляем передние элементы
        if (inputText != null)
            inputText.text = displayText;

        // Обновляем задние элементы только если они существуют
        if (inputTextBack != null)
            inputTextBack.text = displayText;
    }

    private void Update()
    {
        if (!isVisible || isCompleted) return;

        if (playerInRange)
        {
            HighlightDoor(true);

            // Обработка ввода с клавиатуры
            if (Input.anyKeyDown)
            {
                string inputString = Input.inputString;
                bool inputChanged = false;

                if (!string.IsNullOrEmpty(inputString))
                {
                    foreach (char c in inputString)
                    {
                        if (c == '\b') // Backspace
                        {
                            if (currentInput.Length > 0)
                            {
                                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                                inputChanged = true;
                            }
                        }
                        else if (c == '\n' || c == '\r') // Enter
                        {
                            CheckAnswer();
                        }
                        else if (char.IsDigit(c) || c == '-' || c == '.')
                        {
                            currentInput += c;
                            inputChanged = true;
                        }
                    }
                }

                // Обновляем отображаемый текст если ввод изменился
                if (inputChanged)
                {
                    UpdateInputDisplay(currentInput);
                }
            }

            // Нажатие на кнопку взаимодействия
            if (Input.GetKeyDown(interactionKey) && currentInput.Length > 0)
            {
                CheckAnswer();
            }
        }
        else
        {
            HighlightDoor(false);
        }
    }

    private void CheckAnswer()
    {
        if (currentTaskIndex >= tasks.Count) return;

        MathTask currentTask = tasks[currentTaskIndex];

        if (float.TryParse(currentInput, out float playerAnswer))
        {


            if (currentTask.operation == MathOperation.Division)
            {
                playerAnswer = Mathf.Round(playerAnswer * 100f) / 100f;
            }

            if (Mathf.Abs(playerAnswer - currentTask.answer) < 0.01f)
            {
                StartCoroutine(CorrectAnswerRoutine());
            }
            else
            {
                StartCoroutine(WrongAnswerRoutine());
            }
        }
        else
        {
            Debug.Log("Не удалось распарсить ответ");
            StartCoroutine(WrongAnswerRoutine());
        }
    }

    private IEnumerator CorrectAnswerRoutine()
    {
        Debug.Log("Правильный ответ!");

        if (correctSound != null)
            audioSource.PlayOneShot(correctSound);

        yield return StartCoroutine(BlinkColor(correctColor, 3));

        currentTaskIndex++;

        if (currentTaskIndex >= tasks.Count)
        {
            yield return StartCoroutine(CompleteRoutine());
        }
        else
        {
            DisplayCurrentTask();

            // Обновляем цвет текста на передних элементах
            if (inputText != null)
                inputText.color = Color.yellow;

            // Обновляем цвет текста на задних элементах если они есть
            if (inputTextBack != null)
                inputTextBack.color = Color.yellow;
        }
    }

    private IEnumerator WrongAnswerRoutine()
    {
        Debug.Log("Неправильный ответ!");

        if (wrongSound != null)
            audioSource.PlayOneShot(wrongSound);

        yield return StartCoroutine(BlinkColor(wrongColor, 2));

        currentInput = "";
        UpdateInputDisplay("");

        // Возвращаем цвет на передних элементах
        if (inputText != null)
            inputText.color = Color.yellow;

        // Возвращаем цвет на задних элементах если они есть
        if (inputTextBack != null)
            inputTextBack.color = Color.yellow;
    }

    private IEnumerator CompleteRoutine()
    {
        Debug.Log("Все задачи решены!");

        isCompleted = true;

        if (completeSound != null)
            audioSource.PlayOneShot(completeSound);

        if (disappearEffect != null)
        {
            ParticleSystem effect = Instantiate(disappearEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        float blinkTime = 1f;
        float elapsedTime = 0;

        while (elapsedTime < blinkTime)
        {
            doorRenderer.enabled = !doorRenderer.enabled;

            // Передние элементы
            if (taskText != null)
                taskText.gameObject.SetActive(doorRenderer.enabled);
            if (inputText != null)
                inputText.gameObject.SetActive(doorRenderer.enabled);
            if (progressText != null)
                progressText.gameObject.SetActive(doorRenderer.enabled);
            if (inputFieldVisual != null)
                inputFieldVisual.SetActive(doorRenderer.enabled);

            // Задние элементы (только если они существуют)
            if (taskTextBack != null)
                taskTextBack.gameObject.SetActive(doorRenderer.enabled);
            if (inputTextBack != null)
                inputTextBack.gameObject.SetActive(doorRenderer.enabled);
            if (progressTextBack != null)
                progressTextBack.gameObject.SetActive(doorRenderer.enabled);

            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }

        Disappear();
    }

    private IEnumerator BlinkColor(Color color, int times)
    {
        if (doorRenderer == null) yield break;

        Color originalColor = doorRenderer.material.color;

        for (int i = 0; i < times; i++)
        {
            doorRenderer.material.color = color;
            yield return new WaitForSeconds(blinkDuration);
            doorRenderer.material.color = originalColor;
            yield return new WaitForSeconds(blinkDuration);
        }
    }

    private void Disappear()
    {
        isVisible = false;

        if (doorRenderer != null)
            doorRenderer.enabled = false;

        if (doorCollider != null)
            doorCollider.enabled = false;

        // Передние элементы
        if (taskText != null)
            taskText.gameObject.SetActive(false);
        if (inputText != null)
            inputText.gameObject.SetActive(false);
        if (progressText != null)
            progressText.gameObject.SetActive(false);
        if (inputFieldVisual != null)
            inputFieldVisual.SetActive(false);

        // Задние элементы (только если они существуют)
        if (taskTextBack != null)
            taskTextBack.gameObject.SetActive(false);
        if (inputTextBack != null)
            inputTextBack.gameObject.SetActive(false);
        if (progressTextBack != null)
            progressTextBack.gameObject.SetActive(false);
    }

    private void HighlightDoor(bool highlight)
    {
        if (doorRenderer != null)
        {
            if (highlight && !isCompleted)
            {
                doorRenderer.material.color = Color.Lerp(originalColor, Color.cyan, 0.5f);
            }
            else
            {
                doorRenderer.material.color = originalColor;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"OnTriggerEnter: {other.gameObject.name}, Tag: {other.tag}");

        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Игрок в зоне двери!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Игрок покинул зону двери");

            currentInput = "";
            UpdateInputDisplay("");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}