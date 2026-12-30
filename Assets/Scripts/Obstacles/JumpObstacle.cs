using UnityEngine;

public class JumpObstacle : BaseObstacle
{
    [Header("Barra")]
    public Transform barTransform;   // Arrastra el GameObject de la barra
    private bool barKnocked = false;
    private bool barOnGround = false; // Controla si la barra ya cayó al suelo

    [Header("Configuración de dificultad")]
    [Tooltip("Vallas: fáciles (0.8). El perro tiende a acertar más.")]
    public float jumpDifficultyMultiplier = 0.8f;

    /// <summary>
    /// Retorna el multiplicador de dificultad específico para esta valla.
    /// </summary>
    protected override float GetObstacleDifficultyMultiplier() => jumpDifficultyMultiplier;

    // Llamado desde un Trigger separado en la barra (BarCollider)
    // Si error es true, la barra cae automáticamente como falta leve
    public void KnockBar(bool error = false)
    {
        if (barKnocked) return;
        barKnocked = true;

        if (barTransform != null)
        {
            // Rotamos 90 grados para indicar que cayó, pero la mantenemos "en el suelo"
            barTransform.Rotate(0, 0, 90f);
            // Bajamos la barra ligeramente para que quede "sobre el suelo"
            // Ajusta el valor -0.5f según el tamaño de tu obstáculo
            barTransform.position = new Vector3(barTransform.position.x, barTransform.position.y - 0.5f, 0f);

            // Desactivamos el collider2D para que el perro no choque con la barra caída
            var collider = barTransform.GetComponent<Collider2D>();
            if (collider != null) collider.enabled = false;
        }

        if (error)
        {
            // Error del perro: falta leve, barra cae al suelo
            ScoreManager.Instance.AddFault(5);
            AudioManager.Instance.PlayFault();
            barOnGround = true;
        }
        else
        {
            // Toque accidental o sin error grave
            ScoreManager.Instance.AddFault(5);
            AudioManager.Instance.PlayFault();
            barOnGround = true;
        }
    }

    protected override void OnDogEnter(DogController dog)
    {
        // El perro entra en la valla.
        // Para que la "atraviese" y no se quede pegado o vuelva al guía inmediatamente,
        // le damos un pequeño comando de movimiento hacia adelante.

        Vector2 jumpDirection = transform.up; // Asumiendo que 'up' es la dirección de salto en tu prefab

        // Si el perro viene del lado contrario, invertimos la dirección (aunque BaseObstacle ya valida la entrada)
        Vector2 dogToObstacle = (transform.position - dog.transform.position).normalized;
        if (Vector2.Dot(jumpDirection, dogToObstacle) > 0)
        {
            jumpDirection = -jumpDirection;
        }

        // Punto objetivo: 2 unidades por delante del obstáculo
        Vector2 targetPosition = (Vector2)transform.position + (jumpDirection * 2f);

        dog.MoveToObstacle(targetPosition);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isCompleted) return;
        if (other.GetComponent<DogController>() == null) return;

        // Siempre completamos el obstáculo si el perro intentó pasar
        // La barra cayendo no impide que el obstáculo se cuente superado
        CompleteObstacle();
    }

    // La validación ya no bloquea la completitud.
    // Solo importaría para efectos visuales/animación, pero el perro pasa.
    protected override bool ValidateExecution() => true;
}