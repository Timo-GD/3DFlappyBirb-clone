using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class BirdCollision : MonoBehaviour
{
    private bool _isDead = false;
    public bool IsDead => _isDead;
    private void OnCollisionEnter(Collision collision)
    {
        Death();
    }
    private void Death()
    {
        if (GameObject.FindGameObjectWithTag("ScoreTrigger") != null)
            GameObject.FindGameObjectWithTag("ScoreTrigger").SetActive(false);
        GameUI.Instance.EnableRestartText();
        _isDead = true;
    }
    IEnumerator waiter()
    {
        yield return new WaitForSeconds(1000);
    }
}
