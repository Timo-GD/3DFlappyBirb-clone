using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdCollision : MonoBehaviour
{
    [SerializeField] private AudioSource _hitPipeAudio;
    [SerializeField] private AudioSource _hitGroundAudio;
    [SerializeField] private Camera _camera;
    [SerializeField] private float _shakeAmount;
    [SerializeField] private float _decreaseFactor;
    private float _shakeTime;
    private Vector3 _cameraPosition;
    private static BirdCollision _instance;
    public static BirdCollision Instance => _instance;
    private bool _isDead = false;
    public bool IsDead => _isDead;
    private void Start()
    {
        _instance = this;
        _cameraPosition = _camera.transform.localPosition;
    }
    private void Update()
    {
        if (_shakeTime > 0)
        {
            _camera.transform.localPosition = new Vector3(_camera.transform.localPosition.x, Random.insideUnitSphere.y * _shakeAmount, Random.insideUnitSphere.z * _shakeAmount);
            _shakeTime -= Time.deltaTime * _decreaseFactor;
        }
        else
        {
            _camera.transform.localPosition = _cameraPosition;
            _shakeTime = 0;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("MenuGround"))
            return;
        _hitPipeAudio.Play();
        Death();
        _shakeTime = 0.2f;
    }
    private void Death()
    {
        if (GameObject.FindGameObjectWithTag("ScoreTrigger") != null)
            GameObject.FindGameObjectWithTag("ScoreTrigger").SetActive(false);
        _isDead = true;
        BirdScore.Instance.UpdateFarthestDistance();
        BirdScore.Instance.UpdateHighScore();
        GameUI.Instance.SwitchRestartUI(true);
    }

}
