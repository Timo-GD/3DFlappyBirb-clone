using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuUI : MonoBehaviour
{
    private UIDocument _uiD;
    private AudioSource _buttonAudio;
    private Button _playButton;
    private Button _exitButton;
    private Button _challengeButton;
    private VisualElement _challengeMenu;

    private static MenuUI _instance;
    public static MenuUI Instance => _instance;

    private void Awake()
    {
        _buttonAudio = GetComponent<AudioSource>();
        _uiD = GetComponent<UIDocument>();
        _challengeButton = _uiD.rootVisualElement.Q<Button>("ChallengesButton");
        _playButton = _uiD.rootVisualElement.Q<Button>("PlayButton");
        _exitButton = _uiD.rootVisualElement.Q<Button>("ExitButton");
    }

    private void Start()
    {
        _instance = this;
        _playButton.clicked += SwitchToGame;
        _challengeButton.clicked += SwitchToChallenge;
        _exitButton.clicked += QuitGame;
    }

    private void SwitchToGame()
    {
        _buttonAudio.Play();
        SceneManager.LoadScene("Game");
    }
    private void SwitchToChallenge()
    {
        _buttonAudio.Play();
        _uiD.rootVisualElement.visible = false;
        ChallengeUI.Instance.EnableUI();
    }

    private void QuitGame()
    {
        _buttonAudio.Play();
        Application.Quit();
    }

    public void EnableUI()
    {
        _uiD.rootVisualElement.visible = true;
    }
}
