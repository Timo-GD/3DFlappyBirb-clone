using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Pipes"))
            return;
        BirdScore.Instance.UpdateScore();
    }
}
