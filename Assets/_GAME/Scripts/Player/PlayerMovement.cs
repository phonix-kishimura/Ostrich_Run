using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float jumpHeight = 2.0f;
    [SerializeField] private float timeToApex = 0.35f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Slide")]
    [SerializeField, Range(0.3f, 0.9f)] private float slideHeightRatio = 0.5f;

    private Rigidbody2D rb;
    private BoxCollider2D box;

    private Vector2 standSize, standOffset;
    private Vector2 slideSize, slideOffset;
    private float jumpVelocity;

    internal bool IsGrounded { get; private set; }
    internal bool IsSliding { get; private set; }
    internal float AirTime => 2f * timeToApex;
    internal event Action Landed;

    private Vector2 Velocity
    {
        get => rb.linearVelocity;
        set => rb.linearVelocity = value;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        box.isTrigger = false;

        float gravity = 2f * jumpHeight / (timeToApex * timeToApex);
        float worldGravity = Mathf.Abs(Physics2D.gravity.y);
        rb.gravityScale = worldGravity > 0f ? gravity / worldGravity : 1f;
        jumpVelocity = 2f * jumpHeight / timeToApex;

        standSize = box.size;
        standOffset = box.offset;
        slideSize = new Vector2(standSize.x, standSize.y * slideHeightRatio);
        slideOffset = new Vector2(standOffset.x, standOffset.y - (standSize.y - slideSize.y) * 0.5f);

        if (groundCheck == null)
            Debug.LogWarning("PlayerMovement: chưa gán Ground Check", this);
        if (groundLayer.value == 0)
            Debug.LogWarning("PlayerMovement: Ground Layer chưa chọn", this);
    }

    private void FixedUpdate()
    {
        bool wasGrounded = IsGrounded;

        bool touching = groundCheck != null &&
                        Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;

        IsGrounded = touching && Velocity.y <= 0.01f;

        if (!wasGrounded && IsGrounded)
            Landed?.Invoke();
    }

    internal bool Jump()
    {
        if (!IsGrounded) return false;

        Velocity = new Vector2(0f, jumpVelocity);
        IsGrounded = false;
        return true;
    }

    internal void SetSliding(bool value)
    {
        if (IsSliding == value) return;

        IsSliding = value;
        box.size = value ? slideSize : standSize;
        box.offset = value ? slideOffset : standOffset;
    }

    internal void ResetMovement(Vector3 position)
    {
        SetSliding(false);
        Velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = position;
        transform.position = position;
        IsGrounded = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
