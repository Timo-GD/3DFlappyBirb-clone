using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BirdMovement : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _tiltAmount;
    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!GameManager.Instance.IsPlayable)
        {
            GetComponent<PlayerInput>().enabled = false;
            PassiveJump();
        }
        else
        {
            GetComponent<PlayerInput>().enabled = true;
        }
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
    private void PassiveJump()
    {
        Debug.Log("Velocity: " + _rb.linearVelocity);
        Debug.Log("Position: " + _rb.transform.position);
        if (_rb.linearVelocity.y < -6 && _rb.transform.position.y < 1)
            _rb.linearVelocity = Vector3.up * _jumpForce;

    }

    private void OnJump()
    {

        _rb.linearVelocity = Vector3.up * _jumpForce;
    }

    private void OnMove(InputValue value)
    {
        Vector2 MoveVector = value.Get<Vector2>();
        Vector3 position = transform.localPosition;
        if (MoveVector.x == -1 && transform.localPosition.z < 3)
            position.z += 3;
        else if (MoveVector.x == 1 && transform.localPosition.z > -3)
            position.z -= 3;
        else if (MoveVector.y == 1)
            OnJump();
        transform.localPosition = position;
    }
}
