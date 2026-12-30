# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Visión General
**Agility Champions** es un juego de agilidad canina en 2D desarrollado con **Unity 6**. El jugador controla a un guía que dirige a un perro a través de un circuito de obstáculos en un orden específico.

## Arquitectura del Código
El proyecto sigue un patrón basado en Managers centrales y controladores desacoplados:

### Managers (Singletons)
- `GameManager`: Controla el estado global del juego (corriendo, pausado).
- `CircuitManager`: Gestiona la secuencia de obstáculos y el progreso del circuito.
- `ScoreManager`: Maneja el cronómetro, la lógica de faltas y la eliminación.
- `UIManager`: Centraliza la actualización de HUD, menús y pantallas de resultados.
- `AudioManager`: Gestiona la reproducción de música y efectos (SFX).
- `SceneLoader`: Encargado de las transiciones entre escenas.

### Controladores
- `GuideController`: Movimiento del guía mediante Unity Input System (WASD/Flechas).
- `DogController`: IA de seguimiento del perro con lógica de probabilidad de error basada en estadísticas.
- `ObstacleDirector`: (Opcional) Permite enviar al perro a obstáculos específicos mediante comandos.

### Sistema de Obstáculos
- `BaseObstacle`: Clase abstracta que define la lógica de entrada, validación y completitud.
- Subclases: `JumpObstacle`, `TunnelObstacle`, `WeavePolesObstacle` (Slalom), `ContactObstacle` (Pasarela/Balancín), `PauseTableObstacle`.
- `EntryTrigger`: Script auxiliar para validar el sentido de entrada correcto.

### Datos (ScriptableObjects)
- `DogData`, `GuideData`, `TrackData`: Definen estadísticas y configuraciones persistentes.
- `SelectionData`: Almacena las elecciones del jugador entre escenas.

## Guías de Desarrollo
- **Scripts**: Ubicados en `Assets/Scripts/`. Organizados por propósito (Managers, Controllers, UI, Data, Obstacles).
- **Convenciones**:
  - Usar `Instance` para acceso a Managers.
  - Los obstáculos deben heredar de `BaseObstacle`.
  - El perro debe pasar por `EntryTrigger` para validar la entrada en obstáculos que lo requieran.
  - El temporizador y las faltas se gestionan mediante eventos en `ScoreManager`.

## Comandos Útiles (Referencia)
- **Compilación**: Realizada a través del editor de Unity 6.
- **Testing**: Pruebas manuales en el editor usando las escenas en `Assets/Scenes/` (MainMenu, GameScene, ResultsScene).
- **Logs**: Usar `Debug.Log` para trazabilidad de circuitos y errores de lógica.
- **Input**: Configurado en `Assets/PlayerControls.inputactions`.
