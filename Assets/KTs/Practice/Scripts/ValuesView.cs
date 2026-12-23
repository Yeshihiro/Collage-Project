using TMPro;
using UnityEngine;
using Сurrency;

public class ValuesView : MonoBehaviour
{
    [Header("Resource_location_text")]
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _diamondText;

    private void OnEnable()
    {
        S_SpendingCurrency.Subscribe(TypeCurrency.Gold, UpdateGoldText);
        S_SpendingCurrency.Subscribe(TypeCurrency.Diamond, UpdateDiamondText);
    }

    private void OnDisable()
    {
        S_SpendingCurrency.Unsubscribe(TypeCurrency.Gold, UpdateGoldText);
        S_SpendingCurrency.Unsubscribe(TypeCurrency.Diamond, UpdateDiamondText);
    }

    public static void ChangeGold(int amount)
    {
        S_SpendingCurrency.AddCurrency(TypeCurrency.Gold, amount);
        Debug.Log("Золото изменено на: " + amount + ". Текущее золото: " + S_SpendingCurrency.GetCurrency(TypeCurrency.Gold));
    }

    public static void ChangeDiamond(int amount)
    {
        S_SpendingCurrency.AddCurrency(TypeCurrency.Diamond, amount);
        Debug.Log("Алмазы изменены на: " + amount + ". Текущие алмазы: " + S_SpendingCurrency.GetCurrency(TypeCurrency.Diamond));
    }

    private void UpdateGoldText(int value)
    {
        if (_goldText != null)
            _goldText.text = value.ToString();
    }

    private void UpdateDiamondText(int value)
    {
        if (_diamondText != null)
            _diamondText.text = value.ToString();
    }
}
