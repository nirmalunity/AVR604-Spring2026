using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class HUD : MonoBehaviour
{
    private UIDocument m_uiDocument;

    [SerializeField]
    private ScoreManager m_scoreManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private VisualElement m_gameOverScreen;

    private void OnEnable()
    {
        m_uiDocument = gameObject.GetComponent<UIDocument>();
        VisualElement root = m_uiDocument.rootVisualElement;

        VisualElement topBar = root.Q<VisualElement>("TopBar");
        topBar.dataSource = m_scoreManager;

        m_gameOverScreen = root.Q<VisualElement>("GameOver");

        VisualElement retryButton = m_gameOverScreen.Q<VisualElement>("RetryButton");

        Clickable retryClickable = new Clickable(() =>
        {
            HandleRetryEvent();
        });

        retryButton.AddManipulator(retryClickable);

        VisualElement quitButton = m_gameOverScreen.Q<VisualElement>("QuitButton");

        Clickable quitClickable = new Clickable(() =>
        {
            OnApplicationQuit();
        });

        quitButton.AddManipulator(quitClickable);

        GameEvents.Instance.onGameOver += OnGameOver;
        m_gameOverScreen.style.display = DisplayStyle.None;
    }

    private void HandleRetryEvent()
    {
        GameEvents.Instance.OnRetry();

        m_gameOverScreen.AddToClassList("hidden");
        m_gameOverScreen.style.display = DisplayStyle.None;
    }

    private void OnApplicationQuit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }

    private void OnDisable()
    {
        GameEvents.Instance.onGameOver -= OnGameOver;
    }

    private void OnGameOver()
    {
        Debug.Log("Game Over!");
        m_gameOverScreen.RemoveFromClassList("hidden");
        m_gameOverScreen.style.display = DisplayStyle.Flex;
    }

    void Start() { }

    // Update is called once per frame
    void Update() { }
}
