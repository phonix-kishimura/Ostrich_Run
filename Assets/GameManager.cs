using UnityEngine;
using UnityEngine.Events;
public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }
    public void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }


    public bool isPlaying = false;
    public bool isPaused = false;
    public UnityEvent onPlay = new UnityEvent();
    public UnityEvent onGameOver = new UnityEvent();
    public UnityEvent onRestart = new UnityEvent();
    public void StartGame()
    {
        isPlaying = true;
        //StartSpawning();
        DifficultyManager.Instance.SetSpeed();
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }
        onPlay?.Invoke();
    }
    private void Update()
    {
        if (isPlaying)
        {
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.UpdateSpeed();
            }
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.UpdateScore();
            }
        }
    }
    public void PauseGame()
    {
        if (isPaused || !isPlaying)
            return;
        isPaused = true;
        isPlaying = false;
        //StopSpawning();
        DifficultyManager.Instance.PauseSpeed();

    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;
        isPaused = false;
        isPlaying = true;
        DifficultyManager.Instance.ReturnSpeed();
        //StartSpawning;
    }

    public void GameOver()
    {
        if (!isPlaying && !isPaused)
            return;
        //StopSpawning();
        isPlaying = false;
        isPaused = false;
        Time.timeScale = 1f;
        if (DifficultyManager.Instance != null)
        {
            DifficultyManager.Instance.CurrentSpeed = 0f;
        }
        onGameOver?.Invoke();

    }

    public void RestartGame()
    {
        isPlaying = false;
        isPaused = false;
        Time.timeScale = 1f;
        onRestart?.Invoke();
        StartGame();
    }
}
