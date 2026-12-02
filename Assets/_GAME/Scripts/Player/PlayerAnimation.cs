using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Animator animator;

    private static readonly int StateHash = Animator.StringToHash("State");

    private void Awake()
    {
        if (player == null) player = GetComponent<PlayerController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        player.OnStateChanged += Apply;
        Apply(player.CurrentState);
    }

    private void OnDisable()
    {
        player.OnStateChanged -= Apply;
    }

    private void Apply(PlayerState state)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;
        animator.SetInteger(StateHash, (int)state);
    }
}
