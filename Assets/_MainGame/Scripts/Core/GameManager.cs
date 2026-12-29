using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum GameState { Start, Playing, GameOver }
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.Start;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start() => EventsManager.RaiseGameStateChanged(CurrentState);

    public void StartGame()
    {
        CurrentState = GameState.Playing;
        EventsManager.RaiseGameStateChanged(CurrentState);
        // Browser autoplay unlock: pehle button click par silent/short audio init ho jaata hai
        if (ProceduralAudio.Instance != null) ProceduralAudio.Instance.UnlockAudio();
    }

    public void TriggerGameOver()
    {
        if (CurrentState == GameState.GameOver) return;
        CurrentState = GameState.GameOver;
        EventsManager.RaiseGameStateChanged(CurrentState);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
