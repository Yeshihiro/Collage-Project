using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private InputActionReference _interactAction;
    [SerializeField] private float _interactDistance = 10f;
    [SerializeField] private Transform _cameraTransform;

    private void OnEnable()
    {
        _interactAction.action.Enable();
        _interactAction.action.performed += OnInteract;
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        Debug.DrawRay(ray.origin, ray.direction * _interactDistance, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }
    }

}
