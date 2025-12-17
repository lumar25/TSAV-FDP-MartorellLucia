using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 7f;
    public float gravity = -20f;
    public float groundedStickForce = -2f;

    [Header("Rotation")]
    public float mouseSensitivity = 3f;
    public float mouseMultiplier = 100f;
    public Transform cameraPivot;
    public float minPitch = -60f;
    public float maxPitch = 60f;

    [Header("Ground Check")]
    public float groundedGraceTime = 0.25f;

    private float groundedTimer;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isGrounded;
    private float xRotation;
    private PauseMenu menuDePausa;
    private bool groundedAnim;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Start()
    {
        menuDePausa = FindAnyObjectByType(typeof(PauseMenu)).GetComponent<PauseMenu>();
    }

    private void Update()
    {
        if (menuDePausa.isPaused) return;

        Rotate();
        Move();
        controller.Move(Vector3.zero);
        UpdateAnimator();
    }


    private void Rotate()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * mouseMultiplier * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * mouseMultiplier * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    private void Move()
    {
        bool groundedNow = controller.isGrounded;

        if (groundedNow)
            groundedTimer = groundedGraceTime;
        else
            groundedTimer -= Time.deltaTime;

        isGrounded = groundedTimer > 0f;

        if (isGrounded && velocity.y < 0)
            velocity.y = groundedStickForce;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = jumpForce;
            groundedTimer = 0f;
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 finalMove = move * speed;
        finalMove.y = velocity.y;

        controller.Move(finalMove * Time.deltaTime);
    }

    private void UpdateAnimator()
    {
        if (isGrounded)
            groundedAnim = true;
        else if (velocity.y > 0.1f)
            groundedAnim = false;

        animator.SetFloat("MoveX", Input.GetAxisRaw("Horizontal"));
        animator.SetFloat("MoveZ", Input.GetAxisRaw("Vertical"));
        animator.SetFloat("VerticalSpeed", velocity.y);
        animator.SetBool("Grounded", groundedAnim);
    }

}
