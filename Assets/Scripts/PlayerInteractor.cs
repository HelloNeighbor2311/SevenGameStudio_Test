using System;
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRadius = 2f;
    public LayerMask interactableMask;
    private Collider[] hits = new Collider[16];

    private void OnEnable()
    {
        PlayerInputReader.Instance.InteractPressed += TryInteract;
    }
    private void OnDisable()
    {
        if (PlayerInputReader.Instance != null)
            PlayerInputReader.Instance.InteractPressed -= TryInteract;
    }

    private void TryInteract()
    {
        var best = GetInteractable();
        best?.Interact(gameObject);
    }
    public IInteractable GetInteractable()
    {
        Vector3 origin = transform.position;
        int count = Physics.OverlapSphereNonAlloc(origin, interactRadius, hits, interactableMask);
        IInteractable best = null;
        float bestDist = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Collider hit = hits[i];
            var target = hit.GetComponentInParent<IInteractable>();
            if (target == null || (target is Behaviour behaviour && !behaviour.isActiveAndEnabled))
                continue;

            float d = (hit.transform.position - origin).sqrMagnitude;
            if (d < bestDist)
            {
                best = target;
                bestDist = d;
            }
        }
        return best;
    }
}
