using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuPanel : MonoBehaviour
{
    [SerializeField] private Selectable initialSelection;

    internal void Show()
    {
        gameObject.SetActive(true);
        if (!EventSystem.current)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        if (initialSelection && initialSelection.IsInteractable())
        {
            initialSelection.Select();
            return;
        }

        foreach (var item in GetComponentsInChildren<Selectable>())
        {
            if (!item.IsInteractable())
                continue;

            item.Select();
            break;
        }
    }

    internal void Hide() => gameObject.SetActive(false);
}
