using UnityEngine;
using UnityEngine.InputSystem;

public class PanelToggle : MonoBehaviour
{
    [Header("Panel_setting")]
    [SerializeField] private GameObject _panel;

    public void TogglePanel()
    {
        Toggle();
    }

    public void Toggle()
    {
        if (_panel.activeSelf)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Open()
    {
        _panel.SetActive(true);
    }

    public void Close()
    {
        _panel.SetActive(false);
    }
}