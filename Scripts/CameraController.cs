using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Настройки мыши")]
    public float sensitivityX = 2f;
    public float sensitivityY = 2f;

    [Header("Настройки POV")]
    public float fieldOfView = 60f;

    private float xRotation = 0f;
    private Transform playerBody;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        playerBody = transform.parent;

        cam.fieldOfView = fieldOfView;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Поворот камеры мышкой
        float mouseX = Input.GetAxis("Mouse X") * sensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivityY;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }

        // Изменение POV колёсиком мыши
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            fieldOfView -= scroll * 10f;
            fieldOfView = Mathf.Clamp(fieldOfView, 30f, 100f);
            cam.fieldOfView = fieldOfView;
        }
    }
}