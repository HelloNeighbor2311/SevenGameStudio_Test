using System;
using UnityEngine;

[DefaultExecutionOrder(10)]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    [SerializeField] private PlayerInteractor playerInteractor;
    public const string IS_MOVING = "isMoving";
    public const string IS_INTERACTING = "Interact";
    public const string IS_DEATH = "Death";
    private static readonly int IsJumping = Animator.StringToHash("isJumping");
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        PlayerInputReader.Instance.InteractPressed += OnInteractedPressed;
        player.OnGameOver += OngameOver;
    }

    private void OngameOver()
    {
        animator.Play(IS_DEATH);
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
