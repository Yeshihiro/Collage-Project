using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.KT_4
{
    public class FormulaView : MonoBehaviour
    {
        [SerializeField] private FormulaData _formulaData;

        [SerializeField] private TMP_Text _formulaText;
        [SerializeField] private TMP_InputField _xInput;
        [SerializeField] private TMP_InputField _yInput;
        [SerializeField] private Button _calculateButton;
        [SerializeField] private TMP_Text _resultText;

        private float? _x;
        private float? _y;

        private void Awake()
        {
            ValidateInputs();
            _xInput.onValueChanged.AddListener(text =>
            {
                if (float.TryParse(text, out var result))
                    _x = result;
                else
                    _x = null;

                ValidateInputs();
            });
            _yInput.onValueChanged.AddListener(text =>
            {
                if (float.TryParse(text, out var result))
                    _y = result;
                else
                    _y = null;

                ValidateInputs();
            });

            _calculateButton.onClick.AddListener(Calculate);
            
            _formulaText.text = _formulaData.FormulaText;
        }

        private void ValidateInputs()
        {
            _calculateButton.gameObject.SetActive(_x != null && _y != null);
        }

        private void Calculate()
        {
            if (_y == null || _x == null) return;
            
            _resultText.text = _formulaData
                .SomeFormula(_x.Value, _y.Value)
                .ToString(CultureInfo.CurrentCulture);
        }
    }
}