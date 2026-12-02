using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Danh sách dữ liệu chướng ngại vật (Rock 1, 2, 3, Falcon...)")]
    public List<ObstacleData> obstacleDatas = new List<ObstacleData>();

    [Header("Tùy chọn Object Pooling")]
    [Tooltip("Bật để tái sử dụng object từ Pool; tắt nếu muốn Instantiate mới")]
    public bool useObjectPooling = true;

    [Tooltip("Số lượng bản sao tạo sẵn cho mỗi ObstacleData khi dùng Pool")]
    [Min(1)]
    public int poolSizePerData = 6;

    [Header("Tốc độ & khoảng thời gian sinh")]
    public float baseSpeed = 8f;
    public float minSpawnInterval = 1.2f;
    public float maxSpawnInterval = 2.4f;

    private readonly Dictionary<ObstacleData, List<GameObject>> poolDictionary = new Dictionary<ObstacleData, List<GameObject>>();
    private Transform poolContainer;
    private float timer;
    private float nextSpawnTime;

    void Awake()
    {
        if (useObjectPooling)
        {
            InitializePool();
        }
    }

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= nextSpawnTime)
        {
            SpawnObstacle();
            timer = 0f;
            SetNextSpawnTime();
        }
    }

    private void InitializePool()
    {
        GameObject containerObj = new GameObject("PooledObstacles");
        containerObj.transform.SetParent(transform);
        poolContainer = containerObj.transform;

        foreach (ObstacleData data in obstacleDatas)
        {
            if (data == null || data.prefab == null) continue;
            if (poolDictionary.ContainsKey(data)) continue;

            List<GameObject> objectList = new List<GameObject>();
            for (int i = 0; i < poolSizePerData; i++)
            {
                GameObject obj = Instantiate(data.prefab, poolContainer);
                obj.SetActive(false);
                objectList.Add(obj);
            }

            poolDictionary.Add(data, objectList);
        }
    }

    public void SpawnObstacle()
    {
        ObstacleData chosenData = PickWeightedObstacle();
        if (chosenData == null || chosenData.prefab == null) return;

        GameObject obstacleObj = useObjectPooling
            ? GetFromPool(chosenData)
            : Instantiate(chosenData.prefab);

        if (obstacleObj == null) return;

        float heightOffset = chosenData.randomHeightOffset > 0f
            ? Random.Range(-chosenData.randomHeightOffset, chosenData.randomHeightOffset)
            : 0f;

        Vector3 spawnPos = new Vector3(transform.position.x, chosenData.spawnHeightY + heightOffset, 0f);
        obstacleObj.transform.SetPositionAndRotation(spawnPos, Quaternion.identity);
        obstacleObj.name = chosenData.obstacleName;

        ObstacleMovement movement = obstacleObj.GetComponent<ObstacleMovement>();
        if (movement != null)
        {
            movement.speed = baseSpeed * chosenData.speedMultiplier;
        }

        obstacleObj.SetActive(true);
    }

    private GameObject GetFromPool(ObstacleData data)
    {
        if (!poolDictionary.TryGetValue(data, out List<GameObject> objectList))
        {
            objectList = new List<GameObject>();
            poolDictionary[data] = objectList;
        }

        foreach (GameObject obj in objectList)
        {
            if (obj != null && !obj.activeInHierarchy)
            {
                return obj;
            }
        }

        // Tạo object dự phòng nếu hết pool
        GameObject extraObj = Instantiate(data.prefab, poolContainer);
        extraObj.SetActive(false);
        objectList.Add(extraObj);
        return extraObj;
    }

    private ObstacleData PickWeightedObstacle()
    {
        if (obstacleDatas == null || obstacleDatas.Count == 0) return null;

        float totalWeight = 0f;
        foreach (ObstacleData data in obstacleDatas)
        {
            if (data != null && data.prefab != null && data.spawnWeight > 0f)
            {
                totalWeight += data.spawnWeight;
            }
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (ObstacleData data in obstacleDatas)
        {
            if (data == null || data.prefab == null || data.spawnWeight <= 0f) continue;

            cumulative += data.spawnWeight;
            if (roll <= cumulative)
            {
                return data;
            }
        }

        return obstacleDatas[obstacleDatas.Count - 1];
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    // Dọn obstacle
    public void ResetAllObstacles()
    {
        foreach (var pair in poolDictionary)
        {
            foreach (GameObject obj in pair.Value)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                }
            }
        }
        timer = 0f;
        SetNextSpawnTime();
    }
}