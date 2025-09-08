using System.Collections;
using UnityEngine;

public class PipeTrigger : MonoBehaviour
{
    [SerializeField] private PipeGenerator _pipeGenerator;
    private bool _isTriggerd;
    private void Start()
    {
        StartCoroutine(WaitTime(13));
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Pipes"))
            return;
        if (!_isTriggerd)
            _pipeGenerator.GeneratePipe(1);
        // BirdScore.Instance.UpdateScore();
        _isTriggerd = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (_isTriggerd)
            _isTriggerd = false;
    }

    IEnumerator WaitTime(int time)
    {
        gameObject.GetComponent<BoxCollider>().enabled = false;
        yield return new WaitForSeconds(time);
        gameObject.GetComponent<BoxCollider>().enabled = true;
    }
}
