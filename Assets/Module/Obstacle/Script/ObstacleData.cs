using UnityEngine;

public enum ObstacleRockType
{
    Rock1_DoubleHigh,
    Rock2_DoubleLow,
    Rock3_SingleLow,
    Falcon
}

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Game/Dino/Obstacle Data", order = 1)]
public class ObstacleData : ScriptableObject
{
    [Header("Nhận diện chướng ngại vật")]
    public string obstacleName = "Falcon";
    public ObstacleRockType rockType = ObstacleRockType.Falcon;
    public GameObject prefab;

    [Header("Cấu hình vị trí & di chuyển")]
    public float spawnHeightY = -0.5f;

    [Min(0f)]
    public float randomHeightOffset = 0f;

    public float speedMultiplier = 1.2f;

    [Header("Tỷ lệ xuất hiện")]
    [Min(0.1f)]
    public float spawnWeight = 0.8f;

    [TextArea(2, 4)]
    public string notes;
}