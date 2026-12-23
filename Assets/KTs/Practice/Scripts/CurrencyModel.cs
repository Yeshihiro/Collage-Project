using System;

namespace Сurrency
{
    public class CurrencyModel
    {
        private int _value;
        public int Value { get => _value; }

        public Action<int> OnChange;

        public CurrencyModel(int value)
        {
            _value = value;
        }

        public CurrencyModel()
        {
            _value = 0;
        }

        public void AddValue(int value)
        {
            _value += value;
            OnChange?.Invoke(_value);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0)
                return false;

            if (_value - amount >= 0)
            {
                _value -= amount;

                OnChange?.Invoke(_value);
                return true;
            }

            return false;
        }
    }
}
