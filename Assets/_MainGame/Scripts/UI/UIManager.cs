using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject hudPanel;
    public GameObject gameOverPanel;

    [Header("Texts")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestText;
    public TextMeshProUGUI finalScoreText;

    private void OnEnable()
    {
        EventsManager.OnGameStateChanged += UpdatePanels;
        EventsManager.OnScoreChanged += UpdateScore;
    }

    private void OnDisable()
    {
        EventsManager.OnGameStateChanged -= UpdatePanels;
        EventsManager.OnScoreChanged -= UpdateScore;
    }

    private void UpdatePanels(GameState state)
    {
        startPanel.SetActive(state == GameState.Start);
        hudPanel.SetActive(state == GameState.Playing);
        gameOverPanel.SetActive(state == GameState.GameOver);

        if (state == GameState.GameOver && finalScoreText != null)
            finalScoreText.text = "SCORE: " + ScoreManager.Instance.Score;
    }

    private void UpdateScore(int score, int best)
    {
        if (scoreText != null) scoreText.text = score.ToString();
        if (bestText != null) bestText.text = "BEST: " + best;
    }
}
