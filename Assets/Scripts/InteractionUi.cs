using UnityEngine;

public class InteractionUi : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private PlayerInteractor playerInteractor;
    private CanvasGroup prompt;

    private void Awake()
    {
        GameObject panel = container != null ? container : gameObject;
        if (!panel.TryGetComponent(out prompt))
            prompt = panel.AddComponent<CanvasGroup>();

        prompt.alpha = 0f;
        prompt.interactable = false;
        prompt.blocksRaycasts = false;
        panel.SetActive(true);
    }

    private void Update()
    {
        bool visible = playerInteractor != null && playerInteractor.isActiveAndEnabled
            && !InputModeManager.instance.IsUIMode
            && playerInteractor.GetInteractable() != null;
        float alpha = visible ? 1f : 0f;
        if (prompt.alpha != alpha)
            prompt.alpha = alpha;
    }

    private void OnDisable()
    {
        if (prompt != null)
            prompt.alpha = 0f;
    }
}
