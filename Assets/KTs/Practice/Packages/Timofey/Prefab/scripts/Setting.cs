using UnityEngine;
using UnityEngine.InputSystem;

public class PanelToggle : MonoBehaviour
{
    [Header("Panel_setting")]
    [SerializeField] private GameObject _panel;
    private bool _open = true;

    public void Start()
    {
        if (_panel != null)
        {
            _panel.SetActive(!_open);
        }
    }
    public void TogglePanel(InputAction.CallbackContext context)
    {
        if (_panel != null)
        {
            _panel.SetActive(_open);
        }
        else
        {
            Debug.LogWarning("Панель не назначена!");
        }
    }
    public void ClosePanel(InputAction.CallbackContext context)
    {
        if (_panel != null)
        {
            _panel.SetActive(!_open);
        }
    }
}