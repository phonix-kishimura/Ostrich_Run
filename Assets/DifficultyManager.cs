using UnityEngine;

public class DifficultyManager : MonoBehaviour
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
    public static DifficultyManager Instance { get; set; }
    public float CurrentSpeed { get; set; }
    public float StartSpeed = 6f;
    public float Acceleration = 0.08f;
    public float MaxSpeed = 14f;
    public float ElapsedTime = 0f;
    public float SaveSpeed = 0f;
    
    public void SetSpeed()
    {
        CurrentSpeed = StartSpeed;
        ElapsedTime = 0f;
    }
    public void UpdateSpeed()
    {
            ElapsedTime += Time.deltaTime;
            CurrentSpeed = Mathf.Min(StartSpeed + Acceleration * ElapsedTime, MaxSpeed);
    }
    public void PauseSpeed()
    {
        if (CurrentSpeed > 0f)
        {
            SaveSpeed = CurrentSpeed;
            CurrentSpeed = 0f;
        }
        Time.timeScale = 0f;
    }
    public void ReturnSpeed()
    {
        Time.timeScale = 1f;
        if (SaveSpeed > 0f)
        {
            CurrentSpeed = SaveSpeed;
            SaveSpeed = 0f;
        }
        else if (CurrentSpeed <= 0f)
        {
            CurrentSpeed = StartSpeed;
        }
    }
    public void PhaseGame()
    {

    }
}
