using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class BirdMovement : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _tiltAmount;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private AudioSource _moveAudio;
    [SerializeField] private AudioSource _flapAudio;
    private Rigidbody _rb;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.IsPlayable && !BirdCollision.Instance.IsDead)
            PassiveJumping();
        Tilt();
        _rb.AddForce(Physics.gravity);
    }

    private void Tilt()
    {
        float tiltAroundZ = 0;
        tiltAroundZ += _rb.linearVelocity.y * _tiltAmount;
        Quaternion tilt = Quaternion.Euler(0, 0, tiltAroundZ);
        transform.rotation = tilt;
    }
    private void PassiveJumping()
    {
        if (_rb.linearVelocity.y < -6 && _rb.transform.position.y < 0f)
            _rb.linearVelocity = Vector3.up * _jumpForce;
    }

    private void OnJump()
    {
        if (!GameManager.Instance.IsPlayable)
        {
            GameManager.Instance.UpdateGameState(true);
            GameUI.Instance.SwitchRestartUI(false);
        }

        if (BirdCollision.Instance.IsDead)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        _flapAudio.Play();
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z);
        _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    private void OnMove(InputValue value)
    {
        if (BirdCollision.Instance.IsDead)
            return;
        Vector2 MoveVector = value.Get<Vector2>();
        Vector3 position = transform.localPosition;
        if (MoveVector.x == -1 && transform.localPosition.z < 3)
        {
            _moveAudio.Play();
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _rb.linearVelocity.y, 0);
            _rb.AddForce(new Vector3(0, 0, 1) * _moveSpeed);
            // position.z += 3;
        }
        else if (MoveVector.x == 1 && transform.localPosition.z > -3)
        {
            _moveAudio.Play();
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _rb.linearVelocity.y, 0);
            _rb.AddForce(new Vector3(0, 0, -1) * _moveSpeed);
            // position.z -= 3;
        }
        else if (MoveVector.y == 1)
        {
            OnJump();
        }
        _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _rb.linearVelocity.y, 0);

        transform.localPosition = position;
    }

    private void OnEscape()
    {
        if (!GameManager.Instance.IsPlayable)
            GameUI.Instance.SwitchRestartUI(true);
    }
}
