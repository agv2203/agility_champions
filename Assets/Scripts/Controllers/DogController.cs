// Ruta: Assets/Scripts/Controllers/DogController.cs
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class DogController : MonoBehaviour
{
    private DogData dogData;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private GuideController guide;

    // Estado interno del perro
    private enum DogState { Following, Executing, Waiting }
    private DogState currentState = DogState.Following;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    public void Initialize(DogData data, GuideController guideRef)
    {
        dogData = data;
        guide = guideRef;
        if (data.dogSprite != null)
            sr.sprite = data.dogSprite;
    }

    private void FixedUpdate()
    {
        if (dogData == null || guide == null) return;
        if (!GameManager.Instance.isGameRunning) return;
        if (currentState == DogState.Executing) return;

        float dist = Vector2.Distance(rb.position, guide.GetPosition());

        if (dist > dogData.followRadius)
        {
            Vector2 dir = (guide.GetPosition() - rb.position).normalized;
            rb.linearVelocity = dir * dogData.speed;

            // Voltear sprite
            if (dir.x > 0) sr.flipX = false;
            if (dir.x < 0) sr.flipX = true;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // Llamado por BaseObstacle cuando el perro entra en ejecución
    public void SetExecuting(bool executing)
    {
        currentState = executing ? DogState.Executing : DogState.Following;
        if (!executing) rb.linearVelocity = Vector2.zero;
    }

    public bool IsExecuting() => currentState == DogState.Executing;

    public void MoveToObstacle(Vector2 targetPosition)
    {
        StartCoroutine(GoToTarget(targetPosition));
    }

    private IEnumerator GoToTarget(Vector2 target)
    {
        SetExecuting(true);
        while (Vector2.Distance(rb.position, target) > 0.5f)
        {
            Vector2 dir = (target - rb.position).normalized;
            rb.linearVelocity = dir * dogData.speed;
            if (dir.x > 0) sr.flipX = false;
            if (dir.x < 0) sr.flipX = true;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        SetExecuting(false);
    }
}