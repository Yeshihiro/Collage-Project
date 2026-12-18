using TMPro;
using UnityEngine;

public class CookieCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _cookieTMP;
    private int _cookiesCount = 0;

    private void Start()
    {
        _cookieTMP.text = "0";
    }
    private void OnEnable()
    {
        Cookie.GetCookie += AddCookie;
    }

    private void OnDisable()
    {
        Cookie.GetCookie -= AddCookie;
    }

    private void AddCookie()
    {
        ++_cookiesCount;
        _cookieTMP.text = _cookiesCount.ToString();
        Debug.Log("Добавилось печенье");
    }
}
