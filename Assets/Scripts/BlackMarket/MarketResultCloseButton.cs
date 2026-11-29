using UnityEngine;
using UnityEngine.UI;

// The payout display becomes active after the roll and balance update finish.
public class MarketResultCloseButton : MonoBehaviour
{
    [SerializeField] private Button closeButton;

    private void OnEnable()
    {
        closeButton.interactable = true;
    }

    private void OnDisable()
    {
        if (closeButton != null)
            closeButton.interactable = false;
    }
}
