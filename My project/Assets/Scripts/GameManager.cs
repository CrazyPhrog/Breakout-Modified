using UnityEngine;
using UnityEngine.SceneManagement;

public enum BreakoutGameState
{
    Playing,
    Won,
    Lost
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject winPanel;
    public GameObject losePanel;

    public BreakoutGameState State { get; private set; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        State = BreakoutGameState.Playing;

        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void Start()
    {
        ScoreManager.Lives = 3;
    }

    public void WinGame()
    {
        if (State != BreakoutGameState.Playing)
            return;

        State = BreakoutGameState.Won;
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LoseBall()
    {
        if (State != BreakoutGameState.Playing)
            return;

        ScoreManager.Lives--;

        if (ScoreManager.Lives <= 0)
        {
            State = BreakoutGameState.Lost;
            losePanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}