using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleLayers;

    private bool hasHit;

    internal event Action Hit;

    private void Awake()
    {
        if (obstacleLayers.value == 0)
            Debug.LogWarning("PlayerCollision: Obstacle Layers chưa chọn", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;
        if ((obstacleLayers.value & (1 << other.gameObject.layer)) == 0) return;

        hasHit = true;
        Hit?.Invoke();
    }

    internal void ResetHit()
    {
        hasHit = false;
    }
}
