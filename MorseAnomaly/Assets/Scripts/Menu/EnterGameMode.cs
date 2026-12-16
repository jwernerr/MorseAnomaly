using UnityEngine;
using UnityEngine.InputSystem;

public class EnterGameMode : MonoBehaviour
{
    [SerializeField] Transform cameraPosition;
    [SerializeField] Vector2 cameraRestriction;
    private InputSystem_Actions playerInput;
    private BoxCollider collider;

    private bool isInGameMode = false;

    private GameObject player;
    private FirstPersonCamera camera;

    void Awake()
    {
        playerInput = new InputSystem_Actions();

        collider = GetComponent<BoxCollider>();
        collider.isTrigger = true;

        camera = FindAnyObjectByType<FirstPersonCamera>();
    }

    void OnEnable()
    {
        playerInput.Player.Enable();
    }

    void OnDisable()
    {
        playerInput.Player.Disable();
    }

    void OnTriggerEnter(Collider other)
    {
        print("ontriggerenetr");
        if (other.CompareTag("Player"))
        {
            player = other.gameObject;
            playerInput.Player.Interact.started += ToggleMovementAndCameraRestrictions;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInput.Player.Interact.started -= ToggleMovementAndCameraRestrictions;
        }
    }

    void ToggleMovementAndCameraRestrictions(InputAction.CallbackContext ctx)
    {
        CharacterMovement movement = player.GetComponent<CharacterMovement>();

        if (!isInGameMode)
        {
            movement.ToggleMovement(false);
            camera.EnterRestrictedMode(cameraPosition, cameraRestriction.x, cameraRestriction.y);

        }
        else
        {
            movement.ToggleMovement(true);
            camera.ExitRestrictedMode();
        }

        isInGameMode = !isInGameMode;
    }
}
