using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 8f;
    public float leftBoundary = -12f;

    [Header("Tùy chọn chuyển động thêm (ví dụ cho Falcon)")]
    public bool waveVertical = false;
    public float waveAmplitude = 0.35f;
    public float waveFrequency = 4f;

    private float startY;
    private float timeOffset;

    void OnEnable()
    {
        startY = transform.position.y;
        timeOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        float deltaX = -speed * Time.deltaTime;
        float newX = transform.position.x + deltaX;
        float newY = transform.position.y;

        if (waveVertical)
        {
            newY = startY + Mathf.Sin((Time.time * waveFrequency) + timeOffset) * waveAmplitude;
        }

        transform.position = new Vector3(newX, newY, transform.position.z);

        if (transform.position.x < leftBoundary)
        {
            gameObject.SetActive(false);
        }
    }
}