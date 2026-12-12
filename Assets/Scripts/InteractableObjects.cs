using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InteractableObjects : MonoBehaviour, IInteractable
{
    public event Action ButtonTriggered;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform playerPos;
    [SerializeField] private Transform spawnPos;
    private const string IS_TRIGGERED = "isTriggered";
    private bool isTriggered = false;
    public void Interact(GameObject interactor)
    {
        if(!isTriggered){
            switch (gameObject.tag)
            {
                case "Door":
                    ToggleAnimation();
                    StartCoroutine(MoveToNextScene());
                    break;
                case "Button":
                    ToggleAnimation();
                    Debug.Log("Clicked");
                    ButtonTriggered?.Invoke();
                    break;
            }
        }
    }
    IEnumerator MoveToNextScene()
    {
        
        yield return new WaitForSeconds(2f);
        playerPos.position = spawnPos.position;
        isTriggered = false;

    }
    private void ToggleAnimation()
    {
        isTriggered = true;
        animator.SetBool(IS_TRIGGERED, isTriggered);
    }

    
}
