// Ruta: Assets/Scripts/Controllers/GuideController.cs
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class GuideController : MonoBehaviour
{
    private GuideData guideData;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;
    private Vector2 moveInput;
    private PlayerControls controls;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        if (controls == null) controls = new PlayerControls();
        controls.Player.Enable();
        controls.Player.Move.performed += OnMove;
        controls.Player.Move.canceled += OnMoveCanceled;
    }

    private void OnDisable()
    {
        controls.Player.Move.performed -= OnMove;
        controls.Player.Move.canceled -= OnMoveCanceled;
        controls.Player.Disable();
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    public void Initialize(GuideData data)
    {
        guideData = data;
    }

    private void Update()
    {
        if (!GameManager.Instance.isGameRunning) return;
        if (GameManager.Instance.isPaused) return;

        // Actualizar parámetros del Animator
        if (animator != null)
        {
            animator.SetFloat("MoveX", moveInput.x);
            animator.SetFloat("MoveY", moveInput.y);
        }

        animator.SetFloat("Speed", moveInput.magnitude);

        // Determinar dirección dominante para el Animator
        Vector2 animInput = moveInput;
        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            animInput = new Vector2(moveInput.x, 0); // prioriza horizontal
        else
            animInput = new Vector2(0, moveInput.y); // prioriza vertical

        animator.SetFloat("MoveX", animInput.x);
        animator.SetFloat("MoveY", animInput.y);
        animator.SetFloat("Speed", moveInput.magnitude);
    }

    private void FixedUpdate()
    {
        if (guideData == null) return;
        if (!GameManager.Instance.isGameRunning) return;
        if (GameManager.Instance.isPaused) return;

        rb.linearVelocity = moveInput.normalized * guideData.moveSpeed;
    }

    public float GetInfluenceRadius() =>
        guideData != null ? guideData.influenceRadius : 3f;

    public Vector2 GetPosition() => rb.position;
}