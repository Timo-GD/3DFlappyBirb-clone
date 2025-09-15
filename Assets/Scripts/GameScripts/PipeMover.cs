using UnityEngine;
public class PipeMover : MonoBehaviour
{
    [SerializeField] private float _pipeSpeed;
    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        if(!BirdCollision.Instance.IsDead)
            position.x -= _pipeSpeed * Time.deltaTime;
        if (position.x <= -45)
            position.x = 35;
        transform.position = position;
    }
}
