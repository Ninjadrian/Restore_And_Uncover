using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 9f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float climbSpeed = 3f;

    [Header("Camera Look")]
    public Transform cameraTransform;

    [SerializeField] private float mouseLookSensitivity = 0.1f;
    [SerializeField] private float gamepadLookSensitivity = 120f;

    [SerializeField] private float minLookX = -80f;
    [SerializeField] private float maxLookX = 80f;

    [Header("Interactor")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactMask;

    private CharacterController controller;
    private PlayerControls controls;

    private float verticalVelocity;
    private float xRotation = 0f;

    private bool isCrouch = false;
    private bool isOnLadder = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.Play)
            return;

        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        Vector2 lookInput = controls.Player.Look.ReadValue<Vector2>();

        HandleMovement(moveInput);
        HandleLook(lookInput);

        if (controls.Player.Interact.WasPressedThisFrame())
        {
            Interact();
        }

        if (controls.Player.Crouch.WasPressedThisFrame())
        {
            Crouch();
        }

        if (isOnLadder)
        {
            verticalVelocity = 0f;

            if (moveInput.y > 0.1f)
            {
                Vector3 climb = Vector3.up * climbSpeed;

                controller.Move(climb * Time.deltaTime);
            }
        }
    }

    //Movimiento del personaje
    void HandleMovement(Vector2 input)
    {
        Vector3 move = transform.right * input.x + transform.forward * input.y;

        float speed = controls.Player.Sprint.IsPressed() ? runSpeed : walkSpeed;

        controller.Move(move * speed * Time.deltaTime);

        // Gravedad
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }


        // Salto
        if (controls.Player.Jump.WasPressedThisFrame())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    //Rotación de la cámara
    void HandleLook(Vector2 input)
    {
        bool usingGamepad = controls.Player.Look.activeControl?.device is Gamepad;

        float lookX;
        float lookY;

        if (usingGamepad)
        {
            lookX = input.x * gamepadLookSensitivity * Time.deltaTime;
            lookY = input.y * gamepadLookSensitivity * Time.deltaTime;
        }
        else
        {
            lookX = input.x * mouseLookSensitivity;
            lookY = input.y * mouseLookSensitivity;
        }

        xRotation -= lookY;

        xRotation = Mathf.Clamp(xRotation, minLookX, maxLookX);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0, 0);

        transform.Rotate(Vector3.up * lookX);
    }

    //Interacciones con otros elementos
    void Interact()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask))
        {
            //Debug.Log("El objeto es: " + hit.collider.name);

            if (hit.collider.TryGetComponent<IInteractable>(out var interactable))
            {
                interactable.Interact();
            }
        }
    }

    //Agacharse
    void Crouch()
    {
        if (!isCrouch)
        {
            controller.height = 1f;
            cameraTransform.localPosition = new Vector3(0f, 1.1f, 0f);
        }
        else if (isCrouch)
        {
            controller.height = 1.76f;
            cameraTransform.localPosition = new Vector3(0f, 1.6f, 0f);
        }
        isCrouch = !isCrouch;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            isOnLadder = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder"))
        {
            isOnLadder = false;
        }
    }
}
