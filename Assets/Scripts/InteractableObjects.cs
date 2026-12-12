using System;
using System.Collections;
using UnityEngine;

public class InteractableObjects : MonoBehaviour, IInteractable
{
    public event Action ButtonTriggered;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform playerPos;
    [SerializeField] private Transform spawnPos;
    [SerializeField] private GameManager.DoorName doorId;
    private const string IS_TRIGGERED = "isTriggered";
    private bool isTriggered = false;
    private bool hasBeenUsed;

    public void Interact(GameObject interactor)
    {
        switch (gameObject.tag)
        {
            case "Door":
                InteractWithDoor();
                break;
            case "Button":
                InteractWithButton();
                break;
        }
    }
    private void InteractWithDoor()
    {
        Debug.Log($"Door {doorId}: hasBeenUsed={hasBeenUsed}, doorCount={GameManager.Instance.doorCount}");
        if (hasBeenUsed) return;
        hasBeenUsed = true;
        bool isFirstDoor = GameManager.Instance.doorCount == 0;
        ToggleAnimation();
        GameManager.Instance.RegisterDoor(doorId);
        if (isFirstDoor)  StartCoroutine(MoveToNextScene());
    }

    private void InteractWithButton()
    {
        if (isTriggered)
            return;

        ToggleAnimation();
        ButtonTriggered?.Invoke();
    }

    IEnumerator MoveToNextScene()
    {
        yield return new WaitForSeconds(2f);
        playerPos.position = spawnPos.position;
    }

    private void ToggleAnimation()
    {
        isTriggered = true;
        animator.SetBool(IS_TRIGGERED, isTriggered);
    }
}
