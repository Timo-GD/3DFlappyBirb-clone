using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool _isPlayable;
    public bool IsPlayable => _isPlayable;
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    private void Start()
    {
        _instance = this;
        _isPlayable = false;
    }
    private void OnSpace()
    {
        if (BirdCollision.Instance.IsDead)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        _isPlayable = true;
        Debug.Log("IsPlayable: " + _isPlayable);
    }
    public void UpdateGameState(bool GameState)
    {
        _isPlayable = GameState;
    }
}
