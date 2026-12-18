using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 10f;
    [SerializeField] private Camera _camera;

    public void Interact()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector2(.5f, .5f));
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
