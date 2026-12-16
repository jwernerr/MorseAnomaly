using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    public float xSensitivity;
    public float ySensitivity;


    public Transform orientation;

    float xRotation;
    float yRotation;

    InputSystem_Actions playerInput;

    void Awake()
    {
        playerInput = new InputSystem_Actions();

        playerInput.Player.Look.started += OnLookAround;
        playerInput.Player.Look.performed += OnLookAround;
    }

    void OnEnable()
    {
        playerInput.Player.Enable();
    }

    void OnDisable()
    {
        playerInput.Player.Disable();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {

    }

    void OnLookAround(InputAction.CallbackContext ctx)
    {
        Vector2 currentInput = ctx.ReadValue<Vector2>() * Time.deltaTime;
        currentInput.x *= xSensitivity;
        currentInput.y *= ySensitivity;

        print(currentInput);

        yRotation += currentInput.x;
        xRotation -= currentInput.y;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
