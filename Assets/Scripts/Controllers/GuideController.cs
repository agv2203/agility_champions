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
    private Vector2 moveInput;
    private PlayerControls controls;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Inicializar el nuevo Input System
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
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
        if (data.guideSprite != null)
            sr.sprite = data.guideSprite;
    }

    private void Update()
    {
        if (!GameManager.Instance.isGameRunning) return;
        if (GameManager.Instance.isPaused) return;

        // Voltear sprite según dirección horizontal
        if (moveInput.x > 0) sr.flipX = false;
        if (moveInput.x < 0) sr.flipX = true;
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