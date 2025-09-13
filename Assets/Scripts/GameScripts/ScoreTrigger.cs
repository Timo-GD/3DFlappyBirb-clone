using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    // [SerializeField] private Transform _playerTransform;
    // private void FixedUpdate()
    // {
    //     transform.position = _playerTransform.position;
    // }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            BirdScore.Instance.UpdateScore();
    }
}
