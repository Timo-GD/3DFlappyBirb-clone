using UnityEngine;
public class PipeMover : MonoBehaviour
{
    [SerializeField] private float _pipeSpeed;
    private void FixedUpdate()
    {
        Vector3 position = transform.position;

        position.x -= _pipeSpeed * Time.deltaTime;
        transform.position = position;
    }
}
