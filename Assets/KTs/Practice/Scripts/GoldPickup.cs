using UnityEngine;
using Сurrency;

/// <summary>
/// Dropped gold coin that the player collects with the Interact action.
/// </summary>
public class GoldPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private int _amount = 10;
    [SerializeField] private Transform _visual;
    [SerializeField] private float _bobHeight = 0.16f;
    [SerializeField] private float _bobSpeed = 2.4f;
    [SerializeField] private float _spinSpeed = 110f;

    private Vector3 _visualBaseLocalPosition;
    private bool _collected;

    public int Amount => _amount;

    private void Start()
    {
        if (_visual == null && transform.childCount > 0)
            _visual = transform.GetChild(0);

        if (_visual != null)
            _visualBaseLocalPosition = _visual.localPosition;
    }

    private void Update()
    {
        if (_visual == null)
            return;

        float phase = Time.time * _bobSpeed + transform.position.x + transform.position.z;
        _visual.localPosition = _visualBaseLocalPosition + Vector3.up * (Mathf.Sin(phase) * _bobHeight);
        _visual.Rotate(Vector3.up, _spinSpeed * Time.deltaTime, Space.World);
    }

    public void SetAmount(int amount)
    {
        _amount = Mathf.Max(1, amount);
    }

    public void Interact()
    {
        if (_collected)
            return;

        _collected = true;

        if (_amount > 0)
            S_SpendingCurrency.AddCurrency(TypeCurrency.Gold, _amount);

        Destroy(gameObject);
    }

    /// <summary>
    /// Fallback used when a unit has no pickup prefab assigned.
    /// </summary>
    public static GoldPickup CreateRuntime(Vector3 position, int amount)
    {
        GameObject root = new GameObject("GoldPickup");
        root.transform.position = position;

        SphereCollider trigger = root.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.65f;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);

        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        Collider coinCollider = coin.GetComponent<Collider>();
        if (coinCollider != null)
            Destroy(coinCollider);

        coin.transform.SetParent(visual.transform, false);
        coin.transform.localPosition = Vector3.zero;
        coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        coin.transform.localScale = new Vector3(0.75f, 0.07f, 0.75f);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader != null)
        {
            Material material = new Material(shader);
            Color gold = new Color(1f, 0.76f, 0.2f, 1f);
            material.SetColor("_BaseColor", gold);
            material.SetColor("_Color", gold);
            material.SetFloat("_Metallic", 0.55f);
            material.SetFloat("_Smoothness", 0.8f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(0.55f, 0.36f, 0.05f, 1f));
            coin.GetComponent<MeshRenderer>().sharedMaterial = material;
        }

        GoldPickup pickup = root.AddComponent<GoldPickup>();
        pickup._visual = visual.transform;
        pickup.SetAmount(amount);
        return pickup;
    }
}
