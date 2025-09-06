using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    [SerializeField] GameObject _pipes;
    private static PipeGenerator _instance;
    public static PipeGenerator Instance => _instance;

    private void Start()
    {
        _instance = this;
        GeneratePipe();
    }
    public void GeneratePipe()
    {
        GameObject pipeInstance = Instantiate(_pipes, new Vector3(transform.position.x, Random.Range(-2.9f, 0.6f), transform.position.z), transform.localRotation);
    }
}
