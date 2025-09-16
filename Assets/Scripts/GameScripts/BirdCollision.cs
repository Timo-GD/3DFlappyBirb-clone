using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdCollision : MonoBehaviour
{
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
        Death();
    }
    private void Death()
    {
        if (GameObject.FindGameObjectWithTag("ScoreTrigger") != null)
            GameObject.FindGameObjectWithTag("ScoreTrigger").SetActive(false);

        GameUI.Instance.EnableRestartText();
        _isDead = true;
        BirdScore.Instance.UpdateFarthestDistance();
        BirdScore.Instance.UpdateHighScore();
    }
    IEnumerator waiter()
    {
        yield return new WaitForSeconds(1000);
    }
}
