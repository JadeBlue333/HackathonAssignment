using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AutoCloseButton : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private Button returnButton;
    [SerializeField] private float closeDelay = 4f;

    private Coroutine pendingClose;

    public void StartAutoClose()
    {
        if (closeButton == null || !closeButton.isActiveAndEnabled)
            return;

        if (pendingClose != null)
            closeButton.StopCoroutine(pendingClose);

        // Closing the result manually also cancels the timer hosted on its button.
        pendingClose = closeButton.StartCoroutine(CloseAfterDelay());
    }

    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay);
        pendingClose = null;
        closeButton.onClick.Invoke();
        if (returnButton != null && returnButton.isActiveAndEnabled)
            returnButton.onClick.Invoke();
    }
}
