using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public const string IS_MOVING = "isMoving";
    private Animator animator;

    [SerializeField] private PlayerMovement player;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        animator.SetBool(IS_MOVING, player.IsMoving());
    }
}
