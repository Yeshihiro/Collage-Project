using TMPro;
using UnityEngine;

namespace Сurrency
{
    public class CurrencyView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private TypeCurrency _type;
        public TypeCurrency Type { get { return _type; } }

        public void Start()
        {
            S_SpendingCurrency.ApplyCurrencyView(this);
        }

        public void ChangeValue(int value)
        {
            if (_text != null)
                _text.text = value.ToString();
        }

        private void OnDestroy()
        {
            S_SpendingCurrency.Unsubscribe(Type, ChangeValue);
        }
    }
}
