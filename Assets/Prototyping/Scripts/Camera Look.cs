using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CameraLook : MonoBehaviour
{
    public float mouseXSensitivity = 100f;
    public float mouseYSensitivity = 100f;
    public Transform orientation;
    public Slider sensitivitySlider;
    

    private float sensitivityValue;
    private InputAction lookInput;
    private float xRotation;
    private float yRotation;
    

    public bool isActive { get; private set; }

    private void Start()
    {
        if (sensitivitySlider != null)
        {
            // If there is a setting value for sensitivity already, use it. Otherwise, set it to this slider's value
            if (PlayerSettings.CameraSensitivity > 0f) sensitivitySlider.value = PlayerSettings.CameraSensitivity;
            else PlayerSettings.SetCameraSensitivitySetting(sensitivitySlider.value);

            // Save the slider value
            sensitivityValue = sensitivitySlider.value;
        }
        SetActiveCam(true);

        lookInput = InputSystem.actions.FindAction("Look");
    }
    private void LateUpdate()
    {
        if (PauseManager.Instance.GamePaused) return;

        HandleRotation();
    }
    public void HandleRotation()
    {
        if (!isActive) return;

        float mouseX = lookInput.ReadValue<Vector2>().x * mouseXSensitivity * sensitivityValue * Time.deltaTime;
        float mouseY = lookInput.ReadValue<Vector2>().y * mouseYSensitivity * sensitivityValue * Time.deltaTime;


        // Locks vertical rotation between stated values
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85, 90);

        yRotation += mouseX;

        SetRotation(new Vector3(xRotation, yRotation, 0f));
    }
    public void SetRotation(Vector3 rot)
    {
        // Camera vertical and horizontal rotation
        transform.localRotation = Quaternion.Euler(rot.x, rot.y, 0f);

        xRotation = rot.x;
        yRotation = rot.y;
        // Horizontal player rotation
        orientation.rotation = Quaternion.Euler(0f, rot.y, 0f);
    }
    public void SetSentitivityValue()
    {
        if (sensitivitySlider != null)
        {
            PlayerSettings.SetCameraSensitivitySetting(sensitivitySlider.value);
            sensitivityValue = sensitivitySlider.value;
        }
    }
    public void PauseGame(bool isPaused)
    {
        isActive = !isPaused;
        SetActiveCam(!isPaused);
    }
    public void SetActiveCam(bool active)
    {
        Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
        isActive = active;
    }

}
