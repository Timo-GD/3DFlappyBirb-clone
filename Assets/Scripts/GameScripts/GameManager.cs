using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private PipeGenerator _middlePipeGenerator;
    [SerializeField] private PipeGenerator _leftPipeGenerator;
    [SerializeField] private PipeGenerator _rightPipeGenerator;
    private bool _isPlayable;
    public bool IsPlayable => _isPlayable;
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    private void Start()
    {
        _instance = this;
        _isPlayable = false;
    }
    public void UpdateGameState(bool GameState)
    {
        _isPlayable = GameState;
        if (GameState)
        {
            // _middlePipeGenerator.GeneratePipe(3);
            _leftPipeGenerator.GeneratePipe(3);
            // _rightPipeGenerator.GeneratePipe(3);
        }
    }
}
