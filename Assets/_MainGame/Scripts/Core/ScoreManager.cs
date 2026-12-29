using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public ParticleSystem confettiFX;

    public int Score { get; private set; }
    public int BestScore { get; private set; }

    private bool celebratedBest = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        BestScore = PlayerPrefs.GetInt("BestScore", 0);
    }

    private void Start() => EventsManager.RaiseScoreChanged(Score, BestScore);

    public void AddScore(int amount = 1)
    {
        Score += amount;
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt("BestScore", BestScore);
            if (!celebratedBest)
            {
                celebratedBest = true;
                EventsManager.RaiseNewHighScore();
            }
            if (confettiFX != null && !confettiFX.isPlaying)
                confettiFX.Play();
        }

        if (Score > 0 && Score % 20 == 0 && GridManager.Instance != null)
            GridManager.Instance.PulseShrinkGrid();

        EventsManager.RaiseScoreChanged(Score, BestScore);
    }
}
