using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuPanel : MonoBehaviour
{
    [SerializeField] private Selectable initialSelection;

    internal void Show(Selectable preferredSelection = null)
    {
        gameObject.SetActive(true);
        if (!EventSystem.current)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        var selection = preferredSelection ? preferredSelection : initialSelection;
        if (selection && selection.IsInteractable())
        {
            selection.Select();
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
