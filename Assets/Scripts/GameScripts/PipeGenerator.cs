using UnityEngine;

public class PipeGenerator : MonoBehaviour
{
    [SerializeField] GameObject _pipes;
    [SerializeField] GameObject _closedPipes;
    private static PipeGenerator _instance;
    public static PipeGenerator Instance => _instance;

    private void Start()
    {
        _instance = this;
    }
    public void MoveGenerator()
    {
        Vector3 position = new Vector3(35, transform.position.y, transform.position.z);
        transform.position = position;
    }
    public void GeneratePipe(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            int randomHole = Mathf.FloorToInt(Random.Range(0, 2));
            float randomHeight = Random.Range(-2.5f, -1f);
            GameObject pipeInstance;
            Debug.Log(randomHole);
            for (int j = 0; j < 3; j++)
            {
            Debug.Log("Loop");
            if (j == randomHole)
                pipeInstance = Instantiate(_pipes, new Vector3(transform.localPosition.x + (10 * i), randomHeight, transform.localPosition.z - (3.5f * j)), transform.localRotation);
            else
                pipeInstance = Instantiate(_closedPipes, new Vector3(transform.localPosition.x + (10 * i), randomHeight, transform.localPosition.z - (3.5f * j)), transform.localRotation);
            }
        }
        // GameObject pipeInstance;
            // for (int i = 0; i < amount; i++)
            // {
            //     int randomChange = Mathf.FloorToInt(Random.Range(1, 10));
            //     if (randomChange < 7)
            //         pipeInstance = Instantiate(_pipes, new Vector3(Random.Range(transform.localPosition.x, transform.localPosition.x + 5) + 10 * i, Random.Range(-2.5f, -1f), transform.localPosition.z), transform.localRotation);
            //     else if (randomChange > 7)
            //         pipeInstance = Instantiate(_closedPipes, new Vector3(Random.Range(transform.localPosition.x, transform.localPosition.x + 5) + 10 * i, Random.Range(-2.5f, -1f), transform.localPosition.z), transform.localRotation);
            // }
            if (amount >= 3)
                MoveGenerator();
        }
}
