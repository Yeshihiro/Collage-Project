using UnityEngine;
using UnityEngine.InputSystem;

public class inventory_button : MonoBehaviour
{
    [Header("Inventory_panel")]
    [SerializeField] private GameObject _panelInventory;
    private bool _isOpen;

    void Start()
    {
        if (_panelInventory != null)
        {
            _isOpen = _panelInventory.activeSelf;
        }
    }

    public void TogglePanel(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (_panelInventory != null)
        {
            _isOpen = !_isOpen;
            _panelInventory.SetActive(_isOpen);
        }
        else
        {
            Debug.LogWarning("Панель не назначена!");
        }
    }
}