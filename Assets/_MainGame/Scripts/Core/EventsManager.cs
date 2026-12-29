using System;

using UnityEngine;

public static class EventsManager
{
    // Input Events
    public static event Action<Vector2Int> OnMoveInput;
    public static void RaiseMoveInput(Vector2Int dir) => OnMoveInput?.Invoke(dir);

    // Game State Events
    public static event Action<GameState> OnGameStateChanged;
    public static void RaiseGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);

    // Score & Gameplay Events
    public static event Action<int, int> OnScoreChanged;
    public static void RaiseScoreChanged(int score, int best) => OnScoreChanged?.Invoke(score, best);

    public static event Action OnNewHighScore;
    public static void RaiseNewHighScore() => OnNewHighScore?.Invoke();

    public static event Action OnTileCrumble;
    public static void RaiseTileCrumble() => OnTileCrumble?.Invoke();

    public static event Action OnPlayerJump;
    public static void RaisePlayerJump() => OnPlayerJump?.Invoke();

    public static event Action OnRepairTriggered;
    public static void RaiseRepairTriggered() => OnRepairTriggered?.Invoke();

   



}
