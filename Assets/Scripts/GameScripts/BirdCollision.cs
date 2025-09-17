using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdCollision : MonoBehaviour
{
    [SerializeField] AudioSource _hitPipeAudio;
    [SerializeField] AudioSource _hitGroundAudio;
    private static BirdCollision _instance;
    public static BirdCollision Instance => _instance;
    private bool _isDead = false;
    public bool IsDead => _isDead;
    private void Start()
    {
        _instance = this;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("MenuGround"))
            return;
        // if (collision.gameObject.CompareTag("Pipes"))
            _hitPipeAudio.Play();
        // else
        //     _hitGroundAudio.Play();
        Death();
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
