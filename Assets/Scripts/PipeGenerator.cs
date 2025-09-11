using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    [SerializeField] GameObject _pipes;
    [SerializeField] GameObject _closedPipes;
    private int _pipeAmount;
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
        {
            int _randomChange = Mathf.FloorToInt(Random.Range(1, 10));
            if (_randomChange < 7)
            {
                pipeInstance = Instantiate(_pipes, new Vector3(Random.Range(transform.position.x, transform.position.x + 5) + 10 * i, Random.Range(-2.9f, 0f), transform.position.z), transform.localRotation);
                _pipeAmount = 0;
            }
            else if (_randomChange > 7 && _pipeAmount < 2)
            {
                pipeInstance = Instantiate(_closedPipes, new Vector3(Random.Range(transform.position.x, transform.position.x + 5) + 10 * i, Random.Range(-2.9f, 0f), transform.position.z), transform.localRotation);
                _pipeAmount++;
            }
        }
    }
}
