using UnityEngine;

public class PlayerCamera : MonoBehaviour
{


    public float mouseSensitivity = 2f;   
    public float clampAngle = 80f;
    public float cameraDistance = 5f;
    public float cameraHeight = 2f;
    public Transform playerCamera;

    private float rotx;   // Vertical rotation (pitch)
    private float roty;   // Horizontal rotation (yaw) 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        roty = transform.rotation.eulerAngles.y;
        rotx = 0f;
    }

    void Update()
    {
        HandleMouseLook();
        HandleCameraOrbit();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        roty += mouseX;
        rotx += mouseY;

        rotx = Mathf.Clamp(rotx, -clampAngle, clampAngle);

        transform.rotation = Quaternion.Euler(0, roty, 0);
    }

    void HandleCameraOrbit()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("Player Camera is not assigned in the Inspector!");
            return;
        }

        Quaternion camRotation = Quaternion.Euler(-rotx, roty, 0);

        Vector3 localOffset = new Vector3(0, cameraHeight, -cameraDistance);

        Vector3 camOffset = camRotation * localOffset;

        playerCamera.position = transform.position + camOffset;

        playerCamera.LookAt(transform.position + Vector3.up * cameraHeight);
    }
}


