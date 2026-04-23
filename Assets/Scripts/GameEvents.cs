using System;
using UnityEngine;

public class GameEvents
{
    public static GameEvents Instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = new GameEvents();
            }
            return m_instance;
        }
    }
    private static GameEvents m_instance;

    public event Action<int> onAddToScore;

    public event Action OnPlayerDeath;

    public event Action onGameOver;

    public event Action onRetry;

    public void AddToScore(int scoreToAdd = 1)
    {
        onAddToScore?.Invoke(scoreToAdd);
    }

    public void PlayerDeath()
    {
        OnPlayerDeath?.Invoke();
    }

    public void OnGameOver()
    {
        onGameOver?.Invoke();
    }

    public void OnRetry()
    {
        onRetry?.Invoke();
    }
}
