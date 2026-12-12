using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandleStairs : MonoBehaviour
{
    [SerializeField] private InteractableObjects interactable;
    [SerializeField] private List<GameObject> stairs = new List<GameObject>();
    [SerializeField]private Transform destination;
    [SerializeField]private Animator animator;
    void Start()
    {
        interactable.ButtonTriggered += OnButtonTriggered;
    }

    private void OnButtonTriggered()
    {
        animator.Play("StackMovedOut");
        foreach(var i in stairs)
        {
            i.transform.position = destination.transform.position;
        }
    }

   
}
