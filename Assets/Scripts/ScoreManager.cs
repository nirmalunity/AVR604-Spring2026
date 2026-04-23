using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField]
    private int m_score;

    [SerializeField]
    private int m_topscore;

    [SerializeField]
    private int m_currentLives;

    [SerializeField]
    private int m_maxLives;

    public void AddScore(int scoreToAdd = 1)
    {
        m_score += scoreToAdd;
        if (m_score > m_topscore)
        {
            m_topscore = m_score;
        }
    }

    private void OnEnable()
    {
        GameEvents.Instance.onAddToScore += AddScore;
        GameEvents.Instance.OnPlayerDeath += OnPlayerDeath;
        GameEvents.Instance.onRetry += OnRetry;
    }

    private void OnPlayerDeath()
    {
        m_currentLives -= 1;
        if (m_currentLives <= 0)
        {
            GameEvents.Instance.OnGameOver();
            Time.timeScale = 0f; // Pause the game
        }
    }

    private void OnDisable()
    {
        GameEvents.Instance.onAddToScore -= AddScore;
        GameEvents.Instance.OnPlayerDeath -= OnPlayerDeath;
        GameEvents.Instance.onRetry -= OnRetry;
    }

    public void ClearScore()
    {
        m_score = 0;
        m_currentLives = m_maxLives;
    }

    private void OnRetry()
    {
        Time.timeScale = 1f; // Resume the game
        ClearScore();
    }

    private void Awake()
    {
        ClearScore();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
