using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 10f;
    [SerializeField] private Camera _camera;

    public bool CanInteract { get; private set; }

    private void Update()
    {
        RefreshTarget();
    }

    public void Interact()
    {
        Ray ray = GetRay();
        Debug.DrawRay(ray.origin, ray.direction * _interactDistance, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }

        RefreshTarget();
    }

    private void RefreshTarget()
    {
        Ray ray = GetRay();
        CanInteract = Physics.Raycast(ray, out RaycastHit hit, _interactDistance) &&
                      hit.collider.TryGetComponent(out IInteractable _);
    }

    private Ray GetRay()
    {
        Camera cam = _camera != null ? _camera : Camera.main;
        return cam.ViewportPointToRay(new Vector2(0.5f, 0.5f));
    }
}
