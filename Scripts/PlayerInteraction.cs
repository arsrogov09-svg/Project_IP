using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private Transform cameraTransform;

    private void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;

    }

    private void Update()
    {
        // Поворот мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        // Движение
        if (Input.GetKey(KeyCode.W))
        {
            // Движение вперед по направлению взгляда камеры
            Vector3 forward = cameraTransform.forward;
            forward.y = 0; // Убираем вертикальную составляющую
            transform.position += forward * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.S))
        {
            Vector3 back = -cameraTransform.forward;
            back.y = 0;
            transform.position += back * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.A))
        {
            Vector3 left = -cameraTransform.right;
            left.y = 0;
            transform.position += left * speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            Vector3 right = cameraTransform.right;
            right.y = 0;
            transform.position += right * speed * Time.deltaTime;
        }
    }
}