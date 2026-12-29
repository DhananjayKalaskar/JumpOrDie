using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DifficultyLevel
{
    Low, Medium, High
}
[System.Serializable]
public struct DifficultyConfig
{
    public float baseCrumbleDelay;
    public float minCrumbleDelay;
    public float speedRampPerPoint;
    public float repairTileChance;
}
public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }
    public DifficultyLevel CurrentLevel { get; private set; } = DifficultyLevel.Medium;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        int saved = PlayerPrefs.GetInt("Difficulty", (int)DifficultyLevel.Medium);
        CurrentLevel = (DifficultyLevel)saved;
    }

    public void SetDifficulty(int levelIndex)
    {
        CurrentLevel = (DifficultyLevel)levelIndex;
        PlayerPrefs.SetInt("Difficulty", levelIndex);
    }

    public DifficultyConfig GetConfig()
    {
        switch (CurrentLevel)
        {
            case DifficultyLevel.Low:
                return new DifficultyConfig { baseCrumbleDelay = 1.25f, minCrumbleDelay = 0.60f, speedRampPerPoint = 0.010f, repairTileChance = 0.22f };
            case DifficultyLevel.High:
                return new DifficultyConfig { baseCrumbleDelay = 0.65f, minCrumbleDelay = 0.28f, speedRampPerPoint = 0.025f, repairTileChance = 0.08f };
            default: // Medium
                return new DifficultyConfig { baseCrumbleDelay = 0.95f, minCrumbleDelay = 0.38f, speedRampPerPoint = 0.015f, repairTileChance = 0.14f };
        }
    }
}
