using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Soundness : MonoBehaviour
{
    private GameOverManager gameOverManager;

    [Header("HP")]
    [SerializeField] private Image _hpBar;
    [SerializeField] private TextMeshProUGUI _hpText;
    [Header("URM")]
    [SerializeField] private Image _urmBar;
    [SerializeField] private TextMeshProUGUI _lifeText;

    [Header("Stat_max")]
    [SerializeField] private float maxHP = 100f;
    [SerializeField] private float maxURM = 100f;
    [SerializeField] private int maxLife = 3;

    [Header("Stat")]
    [SerializeField] private float HP;
    [SerializeField] private float URM;
    [SerializeField] private int Life;

    void Start()
    {
        HP = PlayerPrefs.GetFloat("HP", maxHP);
        URM = PlayerPrefs.GetFloat("URM", 0f);
        Life = PlayerPrefs.GetInt("Life", maxLife);

        UpdateHP();
        UpdateURM();
        UpdateLife();
    }

    //private void Update()
    //{
    //    HPManager(HP);
    //    URMManager(0);
    //    UpdateLife();
    //}

    public void HPManager(float amount)
    {
        HP += amount;

        if (HP < 0)
        {
            if (Life > 0)
            {
                Life--;
                HP = maxHP;
                URM = 0f;
                PlayerPrefs.SetFloat("URM", URM);
                PlayerPrefs.SetInt("Life", Life);

                UpdateURM();
                UpdateLife();
            }
            else
            {
                HP = 0f;
                gameOverManager.TriggerGameOver();
            }
        }

        if (HP > maxHP) HP = maxHP;

        PlayerPrefs.SetFloat("HP", HP);
        UpdateHP();
    }

    public void URMManager(float amount)
    {
        URM += amount;

        if (URM < 0) URM = 0f;
        if (URM > maxURM) URM = maxURM;

        PlayerPrefs.SetFloat("URM", URM);
        UpdateURM();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0) return;

        if (URM > 0)
        {
            float absorbed = Mathf.Min(URM, damage);
            URMManager(-absorbed);
            damage -= absorbed;
        }

        if (damage > 0)
        {
            HPManager(-damage);
        }
    }

    private void UpdateHP()
    {
        if (_hpBar != null)
        {
            _hpBar.fillAmount = HP / maxHP;
        }
        UpdateStatsText();
    }

    private void UpdateURM()
    {
        if (_urmBar != null)
        {
            _urmBar.fillAmount = URM / maxURM;
        }
        UpdateStatsText();
    }

    private void UpdateStatsText()
    {
        if (_hpText != null)
        {
            int currentHp = Mathf.RoundToInt(HP);
            int maxHp = Mathf.RoundToInt(maxHP);
            int currentUrm = Mathf.RoundToInt(URM);

            _hpText.text = $"{currentHp} / {maxHp} (+{currentUrm})";
        }
    }

    private void UpdateLife()
    {
        if (_lifeText != null)
        {
            _lifeText.text = $"{Life}";
        }
    }
}