using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Shows the "E to interact" HUD prompt while the player is looking at an interactable object.
/// </summary>
public class InteractionPromptView : MonoBehaviour
{
    [SerializeField] private GameObject _promptRoot;
    [SerializeField] private PlayerInteractor _interactor;

    private PlayerInput _playerInput;

    private void Awake()
    {
        if (_promptRoot == null)
            _promptRoot = gameObject;

        _promptRoot.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_interactor == null)
            _interactor = FindAnyObjectByType<PlayerInteractor>();

        if (_playerInput == null)
            _playerInput = FindAnyObjectByType<PlayerInput>();

        bool inputActive = _playerInput == null || _playerInput.inputIsActive;
        bool gameplayActive = inputActive && Cursor.lockState == CursorLockMode.Locked;
        bool visible = gameplayActive && _interactor != null && _interactor.CanInteract;

        if (_promptRoot != null && _promptRoot.activeSelf != visible)
            _promptRoot.SetActive(visible);
    }
}
