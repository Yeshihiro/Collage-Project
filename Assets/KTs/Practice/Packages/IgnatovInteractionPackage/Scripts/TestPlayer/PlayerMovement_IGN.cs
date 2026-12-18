using UnityEngine;

public class PlayerMovement_IGN : MonoBehaviour
{
    [SerializeField] private float _playerSpeed = 5.0f;
    [SerializeField] private float _playerJump = 4.0f;
    [SerializeField] private float _GroundCheckDistanse = 1.1f;

    Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += transform.forward * _playerSpeed * Time.deltaTime;          
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.position += -transform.forward * _playerSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.position += -transform.right * _playerSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.position += transform.right * _playerSpeed * Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded()) 
        {
            _rb.AddForce(Vector3.up * _playerJump , ForceMode.Impulse);
        }
    }
    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _GroundCheckDistanse);
    }
}
