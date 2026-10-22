using UnityEngine;

namespace Project.KT_4
{
    [CreateAssetMenu(fileName = "FormulaData", menuName = "Scriptable Objects/FormulaData")]
    public class FormulaData : ScriptableObject
    {
        [field: SerializeField] public string FormulaText { get; private set; }
        [field: SerializeField] public float SomeConst { get; private set; }
    }
}