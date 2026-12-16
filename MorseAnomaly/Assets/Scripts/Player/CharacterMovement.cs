using System;
using UnityEngine;
using UnityEngine.InputSystem;

//created based on this tutorial: https://youtu.be/bXNFxQpp2qk?si=EbxFFMEQ_h9ioj0i

public class CharacterMovement : MonoBehaviour
{
    #region Variables

    [SerializeField] float speed = 1;
    private bool canMove = true;
    private CharacterController controller;
    private InputSystem_Actions playerInput;

    private Vector2 currentMovementInput;
    private Vector3 currentMovement;
    //bool isMovementPressed;
    //[SerializeField] float rotationFactorPerFrame = 1.0f;
    [SerializeField] Transform orientation;
    Vector3 moveDirection;
    #endregion

    #region Monobehaviour Calls

    void Awake()
    {
        //get references
        playerInput = new InputSystem_Actions();
        controller = GetComponent<CharacterController>();

        //handle inputs
        //playerInput.Player.Move.started += OnMovementInput;
        playerInput.Player.Move.performed += OnMovementInput;
        playerInput.Player.Move.canceled += OnMovementInput;
    }

    void OnEnable()
    {
        playerInput.Player.Enable();
    }

    void OnDisable()
    {
        playerInput.Player.Disable();
    }

    void Update()
    {
        HandleGravity();
        HandleRotation();

        Vector3 finalMovement = moveDirection * speed;
        finalMovement.y = currentMovement.y;
        if (canMove)
        {
            controller.Move(finalMovement * Time.deltaTime);
        }
    }
    #endregion

    #region Methods
    void OnMovementInput(InputAction.CallbackContext ctx)
    {
        //print(ctx.ReadValue<Vector2>());
        currentMovementInput = ctx.ReadValue<Vector2>();

        //set input values
        currentMovement.x = currentMovementInput.x;
        currentMovement.z = currentMovementInput.y;

        //set to false if all axis are set to 0, else true
        //isMovementPressed = currentMovementInput.x != 0 || currentMovementInput.y != 0;
    }

    void HandleRotation()
    {
        //moveDirection = orientation.forward * currentMovementInput.y + orientation.right * currentMovementInput.x;
        moveDirection = orientation.forward * currentMovement.z + orientation.right * currentMovement.x;
        moveDirection.Normalize();
        /* Vector3 positionToLookAt;

        positionToLookAt.x = currentMovement.x;
        positionToLookAt.y = 0.0f;
        positionToLookAt.z = currentMovement.z;

        Quaternion currentRotation = transform.rotation;

        if (isMovementPressed)
        {
            Quaternion targetRotation = Quaternion.LookRotation(positionToLookAt);
            transform.rotation = Quaternion.Slerp(currentRotation, targetRotation, rotationFactorPerFrame * Time.deltaTime);
        } */

    }

    void HandleGravity()
    {
        //print("is grounded: " + controller.isGrounded);
        if (controller.isGrounded)
        {
            float groundedGravity = -.05f;
            currentMovement.y = groundedGravity;
        }
        else
        {
            float gravity = -9.8f;
            currentMovement.y += gravity;
        }
    }

    public void ToggleMovement(bool isMovementOn)
    {
        canMove = isMovementOn;
    }
    #endregion
}
