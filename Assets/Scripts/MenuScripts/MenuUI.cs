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
    }

    private void Start()
    {
        _playButton = _uiD.rootVisualElement.Q<Button>("PlayButton");
        _exitButton = _uiD.rootVisualElement.Q<Button>("ExitButton");

        _playButton.clicked += SwitchToGame;
        _exitButton.clicked += QuitGame;
    }

    private void SwitchToGame()
    {
        // Debug.Log(SceneManager.GetSceneByBuildIndex(0).name);
        SceneManager.LoadScene("Game");
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
