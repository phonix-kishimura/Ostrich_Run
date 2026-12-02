using System;
using UnityEngine;

internal enum PlayerState
{
    Idle = 0,
    Run = 1,
    Jump = 2,
    Slide = 3,
    Hit = 4,
    Dead = 5
}

[RequireComponent(typeof(PlayerMovement), typeof(PlayerCollision))]
public class PlayerController : MonoBehaviour
{
    [Header("Tham chiếu")]
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerCollision playerCollision;

    [Header("Điểm xuất phát")]
    [SerializeField] private Transform startPoint;

    [Header("Tùy chọn")]
    [SerializeField] private bool allowJumpWhileSliding = false;
    [SerializeField] private bool enableControlOnStart = true;

    public event Action OnPlayerHit;
    public event Action OnJump;
    public event Action OnSlideStart;
    public event Action OnSlideEnd;

    internal PlayerState CurrentState { get; private set; } = PlayerState.Idle;
    internal bool IsControlEnabled { get; private set; }
    internal event Action<PlayerState> OnStateChanged;

    private Vector3 startPosition;
    private bool slideHeld;

    public void ResetPlayer()
    {
        IsControlEnabled = false;
        slideHeld = false;
        playerCollision.ResetHit();

        SetState(PlayerState.Idle);
        movement.ResetMovement(startPosition);
    }

    public bool TryJump()
    {
        if (!IsControlEnabled) return false;

        if (CurrentState == PlayerState.Slide)
        {
            if (!allowJumpWhileSliding) return false;
            EndSlide();
        }

        if (CurrentState != PlayerState.Run) return false;
        if (!movement.Jump()) return false;

        SetState(PlayerState.Jump);
        OnJump?.Invoke();
        return true;
    }

    public void SetSlide(bool isSliding)
    {
        if (!IsControlEnabled)
        {
            slideHeld = false;
            return;
        }

        slideHeld = isSliding;

        if (isSliding) TryStartSlide();
        else EndSlide();
    }

    public void SetControlEnabled(bool enabled)
    {
        if (IsControlEnabled == enabled) return;
        IsControlEnabled = enabled;

        if (enabled)
        {
            if (CurrentState == PlayerState.Idle)
                SetState(PlayerState.Run);
        }
        else
        {
            slideHeld = false;
            EndSlide();
        }
    }

    private void Awake()
    {
        if (movement == null) movement = GetComponent<PlayerMovement>();
        if (playerCollision == null) playerCollision = GetComponent<PlayerCollision>();

        startPosition = startPoint != null ? startPoint.position : transform.position;
    }

    private void OnEnable()
    {
        movement.Landed += HandleLanded;
        playerCollision.Hit += HandleHit;
    }

    private void OnDisable()
    {
        movement.Landed -= HandleLanded;
        playerCollision.Hit -= HandleHit;
    }

    private void Start()
    {
        if (!enableControlOnStart) return;

        ResetPlayer();
        SetControlEnabled(true);
    }

    private void TryStartSlide()
    {
        if (CurrentState != PlayerState.Run) return;
        if (!movement.IsGrounded) return;

        movement.SetSliding(true);
        SetState(PlayerState.Slide);
        OnSlideStart?.Invoke();
    }

    private void EndSlide()
    {
        if (CurrentState != PlayerState.Slide) return;

        movement.SetSliding(false);
        SetState(PlayerState.Run);
        OnSlideEnd?.Invoke();
    }

    private void HandleLanded()
    {
        if (CurrentState != PlayerState.Jump) return;

        SetState(PlayerState.Run);
        if (slideHeld) TryStartSlide();
    }

    private void HandleHit()
    {
        if (CurrentState == PlayerState.Hit || CurrentState == PlayerState.Dead) return;

        if (!IsControlEnabled)
        {
            playerCollision.ResetHit();
            return;
        }

        IsControlEnabled = false;
        slideHeld = false;

        SetState(PlayerState.Hit);
        OnPlayerHit?.Invoke();
        SetState(PlayerState.Dead);
    }

    private void SetState(PlayerState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
}
