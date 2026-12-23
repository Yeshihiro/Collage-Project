using UnityEngine;

public class SimpleMouseLook : MonoBehaviour
{
    [SerializeField] private float _sensitivity = 2f;
    [SerializeField] private Transform _playerBody;

    private float _xRotation = 0f;
    private float _yRotation = 0f;
    private Rigidbody _playerRigidbody;

    private void Awake()
    {
        if (_playerBody == null)
            return;

        _playerRigidbody = _playerBody.GetComponent<Rigidbody>();
        _yRotation = _playerBody.eulerAngles.y;
    }

    private void Start()
    {
        _xRotation = Mathf.DeltaAngle(0f, transform.localEulerAngles.x);
        Lock();
    }

    private void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked || _playerBody == null)
            return;

        float mouseX = Input.GetAxis("Mouse X") * _sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _sensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        _yRotation += mouseX;

        if (_playerRigidbody == null)
            _playerBody.rotation = Quaternion.Euler(0f, _yRotation, 0f);
    }

    private void FixedUpdate()
    {
        if (_playerRigidbody == null)
            return;

        // Rotate through the Rigidbody so physics interpolation stays in sync.
        _playerRigidbody.MoveRotation(Quaternion.Euler(0f, _yRotation, 0f));
    }

    public void Lock()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Unlock()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
