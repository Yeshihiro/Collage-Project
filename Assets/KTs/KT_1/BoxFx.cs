using UnityEngine;

public class BoxFx : MonoBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private float _speed = 1f;
    [SerializeField, Range(0f, 1f)] private float _amplitude = 1f;
    [SerializeField] private Color _color1 = Color.white;
    [SerializeField] private Color _color2 = Color.red;

    private void Update()
    {
        var time = (Mathf.Sin(Time.time * _speed) + 0.5f) * _amplitude;
        _light.color = Color.Lerp(_color1, _color2, time);
    }
}