using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Configuration")]
    [SerializeField] private ObstacleData obstacleData;

    public ObstacleData Data => obstacleData;

    public void SetData(ObstacleData data)
    {
        obstacleData = data;
    }

    public float GetSpawnY()
    {
        if (obstacleData == null) return transform.position.y;
        float offset = obstacleData.randomHeightOffset > 0f
            ? Random.Range(-obstacleData.randomHeightOffset, obstacleData.randomHeightOffset)
            : 0f;
        return obstacleData.spawnHeightY + offset;
    }

    public float GetSpeedMultiplier()
    {
        return obstacleData != null ? obstacleData.speedMultiplier : 1f;
    }
}