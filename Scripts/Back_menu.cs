using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Back_menu : MonoBehaviour
{
    

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            // Очищаем все предыдущие слушатели
            button.onClick.RemoveAllListeners();
            // Добавляем новый
            button.onClick.AddListener(OnButtonClick);
        }

    }

    private void OnButtonClick()
    {

        // Принудительно настраиваем курсор
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 1f;

        // Загружаем сцену
        SceneManager.LoadScene(0);
    }
}