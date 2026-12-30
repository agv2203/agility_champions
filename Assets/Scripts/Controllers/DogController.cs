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

    // Devuelve true si el perro comete un error en este momento
    // difficultyMultiplier: 0.2 = muy fácil (poco error), 1.0 = medio, 1.5 = muy difícil (mucho error)
    public bool MakesError(float difficultyMultiplier = 1f)
    {
        // Cuanto menor es la inteligencia, más probabilidad de error
        // intelligence 20 → 5% de error base
        // intelligence 10 → 50% de error base
        // intelligence 1  → 95% de error base

        float baseErrorChance = 1f - ((float)dogData.intelligence / 20f);

        // Ajustar por dificultad del obstáculo
        // Si difficultyMultiplier < 1, reduce el error (más fácil)
        // Si difficultyMultiplier > 1, aumenta el error (más difícil)
        float adjustedErrorChance = baseErrorChance * difficultyMultiplier;

        // Asegurar que se mantenga en rango [0, 1]
        adjustedErrorChance = Mathf.Clamp01(adjustedErrorChance);

        float random = UnityEngine.Random.Range(0f, 1f);
        return random < adjustedErrorChance;
    }
}