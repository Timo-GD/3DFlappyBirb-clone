using UnityEngine;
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
}
