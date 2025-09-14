using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuUI : MonoBehaviour
{
    private UIDocument _uiD;
    private Button _playButton;
    private Button _exitButton;
    private Vector3 _oldPlayButtonScale;
    private Vector3 _oldExitButtonScale;


    private void Awake()
    {
        _uiD = GetComponent<UIDocument>();
        _playButton = _uiD.rootVisualElement.Q<Button>("PlayButton");
        _exitButton = _uiD.rootVisualElement.Q<Button>("ExitButton");
    }

    private void Start()
    {
        _oldPlayButtonScale = _playButton.transform.scale;
        _oldExitButtonScale = _exitButton.transform.scale;
        _playButton.clicked += SwitchToGame;
        _exitButton.clicked += QuitGame;
    }

    private void FixedUpdate()
    {
        if (_playButton.ContainsPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y)))
            _playButton.transform.scale = new Vector3(1.05f, 1.05f, 1.05f);
        else
            _playButton.transform.scale = _oldPlayButtonScale;
        
        // if (_exitButton.ContainsPoint(new Vector2(Input.mousePosition.x, Input.mousePosition.y)))
        //     _exitButton.transform.scale = new Vector3(1.05f, 1.05f, 1.05f);
        // else
        //     _exitButton.transform.scale = _oldExitButtonScale;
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
