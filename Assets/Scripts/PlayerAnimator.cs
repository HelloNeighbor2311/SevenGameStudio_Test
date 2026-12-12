using System;
using UnityEngine;

[DefaultExecutionOrder(10)]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private PlayerInteractor playerInteractor;
    public const string IS_MOVING = "isMoving";
    public const string IS_INTERACTING = "Interact";
    private static readonly int IsJumping = Animator.StringToHash("isJumping");
    private Animator animator;

    [SerializeField] private PlayerMovement player;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        PlayerInputReader.Instance.InteractPressed += OnInteractedPressed;
    }

    private void OnInteractedPressed()
    {
        if( playerInteractor.GetInteractable() != null)
            animator.Play(IS_INTERACTING);
    }

    private void Update()
    {
        animator.SetBool(IS_MOVING, player.IsMoving());
        animator.SetBool(IsJumping, player.IsJumping);
    }
}
