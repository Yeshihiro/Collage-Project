using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    protected static int Gold;
    protected static int Diamond;
    private static NewMonoBehaviourScript Instance;

    [Header("Resource_location_text")]
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _diamondText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Gold = PlayerPrefs.GetInt("Gold", 0);
        Diamond = PlayerPrefs.GetInt("Diamond", 0);

        UpdateGoldText();
        UpdateDiamondText();
    }

    public static void ChangeGold(int amount)
    {
        if (Gold + amount < 0)
        {
            Debug.LogWarning("Недостаточно золота!");
            return;
        }

        Gold += amount;
        PlayerPrefs.SetInt("Gold", Gold);

        if (Instance != null)
        {
            Instance.UpdateGoldText();
        }

        Debug.Log("Золото изменено на: " + amount + ". Текущее золото: " + Gold);
    }

    public static void ChangeDiamond(int amount)
    {
        if (Diamond + amount < 0)
        {
            Debug.LogWarning("Недостаточно алмазов!");
            return;
        }

        Diamond += amount;
        PlayerPrefs.SetInt("Diamond", Diamond);

        if (Instance != null)
        {
            Instance.UpdateDiamondText();
        }

        Debug.Log("Алмазы изменены на: " + amount + ". Текущие алмазы: " + Diamond);
    }

    private void UpdateGoldText()
    {
        if (_goldText != null)
        {
            _goldText.text = Gold.ToString();
        }
    }

    private void UpdateDiamondText()
    {
        if (_diamondText != null)
        {
            _diamondText.text = Diamond.ToString();
        }
    }
}