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
        Tilt();
    }

    private void Tilt()
    {
        if (GetComponent<BirdCollision>().IsDead)
            return;
        float tiltAroundZ = 0;
        _rb.AddForce(Physics.gravity);
        tiltAroundZ += _rb.linearVelocity.y * _tiltAmount;
        Quaternion tilt = Quaternion.Euler(0, 0, tiltAroundZ);
        transform.rotation = tilt;
    }

    private void OnJump()
    {
        if (GetComponent<BirdCollision>().IsDead)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        else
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
