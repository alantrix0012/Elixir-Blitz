using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public static event Action<int> OnScoreChanged;
    private int highScore;
    private const string HIGH_SCORE_KEY = "HIGH_SCORE";

    private int score = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
    }


    public void AddScore(int points)
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        score += points;
        OnScoreChanged?.Invoke(score);
    }

    public int GetScore()
    {
        return score;
    }

    public void ResetScore()
    {
        score = 0;
    }

    public void CheckForHighScore()
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
            PlayerPrefs.Save();
        }
    }

    public int GetHighScore()
    {
        return highScore;
    }

}
