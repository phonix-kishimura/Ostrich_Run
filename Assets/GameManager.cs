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
    //event khi startgame
    public UnityEvent onPlay = new UnityEvent();
    //event khi Gameover
    public UnityEvent onGameOver = new UnityEvent();
    //event khi PauseGame
    public UnityEvent onPauseGame = new UnityEvent();
    //event khi ResumeGame
    public UnityEvent onResumeGame = new UnityEvent();

    //event khi restart
    public UnityEvent onRestart = new UnityEvent();
    public void StartGame()
    {
        isPlaying = true;
        // đặt tộc độ game bình thường 
        Time.timeScale = 1f;
        // tránh lỗi bị null khi tạo
        if (DifficultyManager.Instance != null)
        {
            DifficultyManager.Instance.SetSpeed();
        }
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }
        //thông báo cho script khác khi start
        onPlay?.Invoke();
    }
    private void Update()
    {
        if (isPlaying)
        {
            // tránh lỗi bị null khi tạo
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
        DifficultyManager.Instance.PauseSpeed();
        // đặt tộc độ game bi đóng băng
        Time.timeScale = 0f;
        //thông báo cho script khác khi dừng
        onPauseGame?.Invoke();

    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;
        isPaused = false;
        isPlaying = true;
        DifficultyManager.Instance.ReturnSpeed();
        // trả tộc độ game về bình thường
        Time.timeScale = 1f;
        //thông báo cho script khác khi tiếp tục
        onResumeGame?.Invoke();
    }

    public void GameOver()
    {
        if (!isPlaying && !isPaused)
            return;
        isPlaying = false;
        isPaused = false;
        Time.timeScale = 1f;
        if (DifficultyManager.Instance != null)
        {
            //speed = 0 khi GameOver
            DifficultyManager.Instance.CurrentSpeed = 0f;
        }
        //thông báo cho script khác khi GameOVer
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
