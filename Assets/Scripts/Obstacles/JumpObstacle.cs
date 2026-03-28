// Ruta: Assets/Scripts/Obstacles/JumpObstacle.cs
using UnityEngine;

public class JumpObstacle : BaseObstacle
{
    [Header("Barra")]
    public Transform barTransform;   // Arrastra el GameObject de la barra
    private bool barKnocked = false;

    // Llamado desde un Trigger separado en la barra (BarCollider)
    public void KnockBar()
    {
        if (barKnocked) return;
        barKnocked = true;
        ScoreManager.Instance.AddFault(5);
        AudioManager.Instance.PlayFault();
        // Aquí podrías animar la barra cayendo
        if (barTransform != null)
            barTransform.Rotate(0, 0, 90f);
    }

    protected override void OnDogEnter(DogController dog)
    {
        // El perro pasa por debajo — validamos al salir (OnTriggerExit2D)
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isCompleted) return;
        if (other.GetComponent<DogController>() == null) return;

        if (ValidateExecution())
            CompleteObstacle();
    }

    protected override bool ValidateExecution() => !barKnocked;
}