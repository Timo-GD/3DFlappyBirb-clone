using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    [SerializeField] GameObject _pipes;
    private static PipeGenerator _instance;
    public static PipeGenerator Instance => _instance;

    private void Start()
    {
        _instance = this;
        GeneratePipe(3);
        MoveGenerator();
    }
    private void MoveGenerator()
    {
        Vector3 position = transform.position;
        position.x = 35;
        transform.position = position;
    }
    public void GeneratePipe(int amount)
    {
        GameObject pipeInstance;
        for (int i = 0; i < amount; i++)
            pipeInstance = Instantiate(_pipes, new Vector3(Random.Range(transform.position.x, transform.position.x + 5) + 10 * i, Random.Range(-2.9f, 0.6f), transform.position.z), transform.localRotation);
    }
}
