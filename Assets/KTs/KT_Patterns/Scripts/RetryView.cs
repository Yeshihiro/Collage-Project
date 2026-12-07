using System;
using UnityEngine;
using UnityEngine.UI;

namespace KTs.KT_Patterns.Scripts
{
    public class RetryView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _button;

        public event Action RetryRequested;

        private void Awake()
        {
            _button.onClick.AddListener(OnRetryClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnRetryClicked);
        }

        public void Show()
        {
            _panel.SetActive(true);
        }

        public void Hide()
        {
            _panel.SetActive(false);
        }

        private void OnRetryClicked()
        {
            RetryRequested?.Invoke();
        }
    }
}
