using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuUI : MonoBehaviour
{
    private UIDocument _uiD;
    private Button _playButton;
    private Button _exitButton;

    private void Awake()
    {
        _uiD = GetComponent<UIDocument>();
        _playButton = _uiD.rootVisualElement.Q<Button>("PlayButton");
        _exitButton = _uiD.rootVisualElement.Q<Button>("ExitButton");
    }

    private void Start()
    {
        _playButton.clicked += SwitchToGame;
        _exitButton.clicked += QuitGame;
    }

    private void SwitchToGame()
    {
        SceneManager.LoadScene("Game");
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
