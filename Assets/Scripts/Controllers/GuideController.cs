// Ruta: Assets/Scripts/Controllers/GuideController.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class GuideController : MonoBehaviour
{
    private GuideData guideData;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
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

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Voltear sprite según dirección horizontal
        if (moveInput.x > 0) sr.flipX = false;
        if (moveInput.x < 0) sr.flipX = true;
    }

    private void FixedUpdate()
    {
        if (guideData == null) return;
        rb.linearVelocity = moveInput.normalized * guideData.moveSpeed;
    }

    public float GetInfluenceRadius() =>
        guideData != null ? guideData.influenceRadius : 3f;

    public Vector2 GetPosition() => rb.position;
}