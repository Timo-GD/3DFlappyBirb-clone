using UnityEngine;

public class PipeTrigger : MonoBehaviour
{
    [SerializeField] private PipeGenerator _pipeGenerator;
    private bool _isTriggerd;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Pipes"))
            return;
        if (!_isTriggerd)
            _pipeGenerator.GeneratePipe();
        // BirdScore.Instance.UpdateScore();
        _isTriggerd = true;   
    }

    private void OnTriggerExit(Collider other)
    {
        if (_isTriggerd)
            _isTriggerd = false;
    }
}
