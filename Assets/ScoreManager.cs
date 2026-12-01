using UnityEngine;

public class ScoreManager : MonoBehaviour
{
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
    public static ScoreManager Instance { get; set; }
    public float Distance { get;  set; }

    public float CurrentScore = 0f;

    public string PrettyScore()
    {
        return Mathf.FloorToInt(CurrentScore).ToString();
    }
    public void UpdateScore()
    {
        Distance += DifficultyManager.Instance.CurrentSpeed * Time.deltaTime;
        CurrentScore = Mathf.FloorToInt(Distance);
    }
    public void ResetScore()
    {
        Distance = 0f;
        CurrentScore = 0f;
    }

}
