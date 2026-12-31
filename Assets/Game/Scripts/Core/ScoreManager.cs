using UnityEngine;

namespace JumpOrDie.Game
{
    public class ScoreManager : MonoBehaviour
    {
        public int CurrentScore { get; private set; }

        public void ResetScore()
        {
            CurrentScore = 0;
        }

        public void AddPoint(string difficultyName)
        {
            CurrentScore++;
            string key = GetBestScoreKey(difficultyName);
            int bestScore = PlayerPrefs.GetInt(key, 0);
            if (CurrentScore > bestScore)
            {
                PlayerPrefs.SetInt(key, CurrentScore);
                PlayerPrefs.Save();
            }
        }

        public int GetBestScore(string difficultyName)
        {
            return PlayerPrefs.GetInt(GetBestScoreKey(difficultyName), 0);
        }

        private static string GetBestScoreKey(string difficultyName)
        {
            return $"JumpOrDie_Best_{difficultyName}";
        }
    }
}