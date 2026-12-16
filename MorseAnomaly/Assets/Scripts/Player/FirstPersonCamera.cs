using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    public float xSensitivity;
    public float ySensitivity;

    private float xRestriction = 90;
    private float yRestriction = 180;


    public Transform orientation;

    float xRotation;
    float yRotation;

    InputSystem_Actions playerInput;

    private MoveCamera moveCamera;

    void Awake()
    {
        playerInput = new InputSystem_Actions();

        playerInput.Player.Look.started += OnLookAround;
        playerInput.Player.Look.performed += OnLookAround;

        moveCamera = GetComponentInParent<MoveCamera>();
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

        //print(currentInput);

        yRotation += currentInput.x;
        xRotation -= currentInput.y;

        xRotation = Mathf.Clamp(xRotation, -xRestriction, xRestriction);
        yRotation = Mathf.Clamp(yRotation, -yRestriction, yRestriction);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    public void EnterRestrictedMode(Transform _cameraPosition, float _xRestriction, float _yRestriction)
    {
        moveCamera.SetCameraPosition(_cameraPosition);
        xRestriction = _xRestriction;
        yRestriction = _yRestriction;
    }

    public void ExitRestrictedMode()
    {
        moveCamera.SetCameraPosition(moveCamera.playerCameraPosition);
        xRestriction = 90;
        yRestriction = 180;
    }
}
