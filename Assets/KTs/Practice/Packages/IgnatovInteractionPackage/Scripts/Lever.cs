using UnityEngine;
using UnityEngine.Events;

public class Lever : MonoBehaviour, IInteractable
{
    public UnityEvent OnActivate;
    public UnityEvent OnDeactivate;

    private bool _isActivated = false;

    public void Interact()
    {
        _isActivated = !_isActivated;
        (_isActivated ? OnActivate : OnDeactivate)?.Invoke();
        Debug.Log("Рычаг нажат!");
    }
}
