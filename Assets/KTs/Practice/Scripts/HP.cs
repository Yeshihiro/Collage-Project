using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Soundness : MonoBehaviour
{
    [SerializeField] private GameOverManager gameOverManager;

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

    public bool IsDefeated { get; private set; }
    public float CurrentHP => HP;
    public float CurrentURM => URM;
    public int CurrentLife => Life;
    public float MaxHP => maxHP;
    public int MaxLife => maxLife;

    void Start()
    {
        HP = PlayerPrefs.GetFloat("HP", maxHP);
        URM = PlayerPrefs.GetFloat("URM", 0f);
        Life = PlayerPrefs.GetInt("Life", maxLife);

        // A finished run should not leave the next start with zero lives or health.
        if (Life <= 0)
        {
            Life = maxLife;
            HP = maxHP;
            URM = 0f;
            SaveState();
        }
        else if (HP <= 0f)
        {
            HP = maxHP;
            URM = 0f;
            SaveState();
        }

        HP = Mathf.Clamp(HP, 0f, maxHP);
        URM = Mathf.Clamp(URM, 0f, maxURM);

        UpdateHP();
        UpdateURM();
        UpdateLife();
    }

    public void HPManager(float amount)
    {
        if (IsDefeated)
            return;

        HP += amount;
        if (HP > maxHP) HP = maxHP;

        if (HP <= 0f)
        {
            HandleLethalDamage();
            return;
        }

        SaveState();
        UpdateHP();
    }

    private void HandleLethalDamage()
    {
        Life = Mathf.Max(0, Life - 1);

        if (Life > 0)
        {
            HP = maxHP;
            URM = 0f;
            SaveState();
            UpdateHP();
            UpdateURM();
            UpdateLife();
            return;
        }

        HP = 0f;
        URM = 0f;
        IsDefeated = true;
        SaveState();
        UpdateHP();
        UpdateURM();
        UpdateLife();

        if (gameOverManager == null)
            gameOverManager = FindAnyObjectByType<GameOverManager>(FindObjectsInactive.Include);

        if (gameOverManager != null)
            gameOverManager.TriggerGameOver();
        else
            Debug.LogWarning("Soundness: no GameOverManager found in the scene.");
    }

    public void URMManager(float amount)
    {
        if (IsDefeated)
            return;

        URM += amount;

        if (URM < 0) URM = 0f;
        if (URM > maxURM) URM = maxURM;

        PlayerPrefs.SetFloat("URM", URM);
        UpdateURM();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0 || IsDefeated)
            return;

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

    public static void ResetSavedState()
    {
        PlayerPrefs.DeleteKey("HP");
        PlayerPrefs.DeleteKey("URM");
        PlayerPrefs.DeleteKey("Life");
        PlayerPrefs.Save();
    }

    private void SaveState()
    {
        PlayerPrefs.SetFloat("HP", HP);
        PlayerPrefs.SetFloat("URM", URM);
        PlayerPrefs.SetInt("Life", Life);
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
