using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BirdMenuMovement : MonoBehaviour
{
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _tiltAmount;
    private bool _isGrounded;
    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        _rb.AddForce(Physics.gravity);
        Tilt();
    }

    private void Tilt()
    {
        float tiltAroundZ = 13;
        tiltAroundZ += _rb.linearVelocity.y * _tiltAmount;
        if (tiltAroundZ < 13)
            tiltAroundZ = 13;
        Quaternion tilt = Quaternion.Euler(0, 120, tiltAroundZ);
        transform.rotation = tilt;
    }

    private void OnJump()
    {
        if (!_isGrounded)
            return;
        _rb.linearVelocity = Vector3.up * _jumpForce;
        _isGrounded = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        _isGrounded = true;
    }
}
