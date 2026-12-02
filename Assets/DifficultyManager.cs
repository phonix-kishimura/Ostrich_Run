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
    // đặt speed khi start
    public void SetSpeed()
    {
        CurrentSpeed = StartSpeed;
        ElapsedTime = 0f;
    }
    //speed tăng theo thời gian
    public void UpdateSpeed()
    {
            ElapsedTime += Time.deltaTime;
            CurrentSpeed = Mathf.Min(StartSpeed + Acceleration * ElapsedTime, MaxSpeed);
    }
    //speed khi dừng game
    public void PauseSpeed()
    {
        if (CurrentSpeed > 0f)
        {
            SaveSpeed = CurrentSpeed;
            CurrentSpeed = 0f;
        }
    }
    //trả speed khi tiếp tục
    public void ReturnSpeed()
    {
        if (SaveSpeed > 0f)
        {
            CurrentSpeed = SaveSpeed;
            SaveSpeed = 0f;
        }
        // đặt speed ban đầu nếu speed hiện tại âm
        else if (CurrentSpeed <= 0f)
        {
            CurrentSpeed = StartSpeed;
        }
    }
    //giai đoạn game
    public void PhaseGame()
    {

    }
}
