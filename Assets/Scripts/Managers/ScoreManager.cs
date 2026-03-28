using System;
using UnityEngine;

// Ruta: Assets / Scripts / Managers / ScoreManager.cs
using UnityEngine;
using System;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    // Eventos para que la UI se actualice sola
    public event Action<float> OnTimeUpdated;
    public event Action<int> OnFaultsUpdated;
    public event Action OnRunFinished;
    public event Action OnEliminated;      // nuevo — avisa a la UI de eliminación

    [Header("Configuración de tiempos")]
    public float maxTimeToStart = 30f;   // segundos para llegar al obstáculo 1
    public float maxCourseTime = 120f;  // 2 minutos máximo en pista
    public int maxFaults = 15;    // 15 puntos = eliminado

    // Estado
    private float elapsedTime = 0f;
    private int faults = 0;
    private bool timerActive = false;
    private bool circuitStarted = false;  // true cuando pasa el obstáculo 1
    private bool isEliminated = false;
    private float timeToStartTimer = 0f;   // cuenta los 30s antes del obstáculo 1

    // Propiedades públicas de solo lectura
    public float ElapsedTime => elapsedTime;
    public int Faults => faults;
    public bool IsEliminated => isEliminated;
    public float FinalScore => isEliminated ? 9999f : (faults * 100f) + elapsedTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!timerActive) return;

        // Antes del obstáculo 1 — contar los 30 segundos de salida
        if (!circuitStarted)
        {
            timeToStartTimer += Time.deltaTime;

            // Actualizar contador visual
            float remaining = maxTimeToStart - timeToStartTimer;
            UIManager.Instance?.UpdateStartCountdown(remaining);

            if (timeToStartTimer >= maxTimeToStart)
            {
                UIManager.Instance?.HideStartCountdown();
                Eliminate("Tiempo de salida superado");
            }
            return;
        }

        // Ocultar contador cuando el circuito arranca
        
            UIManager.Instance?.HideStartCountdown();

        // Durante el circuito — contar el tiempo en pista
        elapsedTime += Time.deltaTime;
        OnTimeUpdated?.Invoke(elapsedTime);

        // Tiempo máximo en pista superado
        if (elapsedTime >= maxCourseTime)
        {
            Debug.Log("Tiempo máximo en pista superado.");
            FinishRun();
        }
    }

    // --- Control del timer ---

    public void StartTimer()
    {
        elapsedTime = 0f;
        faults = 0;
        timerActive = true;
        circuitStarted = false;
        isEliminated = false;
        timeToStartTimer = 0f;
    }

    // Llamado cuando el perro pasa el obstáculo 1
    public void OnCircuitStarted()
    {
        circuitStarted = true;
        UIManager.Instance?.HideStartCountdown();
        Debug.Log("Circuito iniciado — cronómetro arrancado.");
    }

    public void StopTimer() => timerActive = false;

    public void FinishRun()
    {
        StopTimer();
        OnRunFinished?.Invoke();
    }

    // --- Faltas ---

    public void AddFault(int amount = 5)
    {
        faults += amount;
        OnFaultsUpdated?.Invoke(faults);

        if (faults >= maxFaults)
            Eliminate($"Eliminado por faltas ({faults} puntos)");
    }

    // --- Eliminación por orden incorrecto ---

    public void EliminateForWrongOrder()
    {
        Eliminate("Eliminado por obstáculo fuera de orden");
    }

    // --- Eliminación ---

    private void Eliminate(string reason)
    {
        if (isEliminated) return; // evitar eliminar dos veces

        isEliminated = true;
        Debug.Log($"ELIMINADO — {reason}");
        OnEliminated?.Invoke();
        // El perro puede seguir — NO llamamos FinishRun() aquí
    }

    public void ResetData()
    {
        elapsedTime = 0f;
        faults = 0;
        timerActive = false;
        circuitStarted = false;
        isEliminated = false;
        timeToStartTimer = 0f;
    }
}