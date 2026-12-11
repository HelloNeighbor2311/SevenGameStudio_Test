using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRadius = 2f;
    public LayerMask interactableMask;

    private void Onnable()
    {
        PlayerInput.Instance.InteractPressed += TryInteract;
    }
    private void OnDisable()
    {
        PlayerInput.Instance.InteractPressed -= TryInteract;
    }

    private void TryInteract()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius, interactableMask);
        IInteractable best = null;
        float bestDist = float.MaxValue;
        foreach(var c in hits)
        {
            if(!c.TryGetComponent(out IInteractable target)) continue;
            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < bestDist)
            {
                best = target;
                bestDist = d;
            }
            best?.Interact(gameObject);
        }
    }
}
