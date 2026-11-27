using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _torqueForce;
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraTrans;
    private float _rotationX;
    private float _rotationY;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _cameraTrans = Camera.main.transform;

        _rotationX = transform.localEulerAngles.y;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        HandleRotation(mouseX, mouseY);
        HandlePlayerMovement(vertical, horizontal);
        HandleBallRotation(mouseX, vertical, horizontal);
    }

    private void HandleRotation(float mouseX, float mouseY)
    {
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        _rotationX += mouseX * _mouseSensitivity;

        _cameraTrans.localEulerAngles = new Vector3(-_rotationY, 0, 0);
        transform.localEulerAngles = new Vector3(0, _rotationX, 0);

    }
    private void HandlePlayerMovement(float vertical, float horizontal)
    {
        transform.Translate(horizontal * _moveSpeed * Time.deltaTime, 0, 0);
        transform.Translate(0, 0, vertical * _jump * Time.deltaTime);

        _animator.SetBool("walking", vertical != 0 || horizontal != 0);

        if (_isGrounded && Input.GetAxis("Jump") != 0)
        {
            _animator.SetTrigger("jump");
            _playerRigidbody.linearVelocity = new Vector3(_playerRigidbody.linearVelocity.x, 0f, _playerRigidbody.linearVelocity.z);
            _playerRigidbody.AddForce(Vector3.up * _jump, ForceMode.Impulse);

            _ballRigidbody.linearVelocity = new Vector3(_ballRigidbody.linearVelocity.x, 0f, _ballRigidbody.linearVelocity.z);
            _ballRigidbody.AddForce(Vector3.up * _jump, ForceMode.Impulse);
            _isGrounded = false;
        }
    }

    private void HandleBallRotation(float mouseX, float vertical, float horizontal)
    {
        _ballRigidbody.AddTorque((
            ((horizontal + mouseX * _mouseSensitivity) * transform.forward) +
            (vertical * transform.right))
            * _torqueForce
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
}
