using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    [SerializeField] UIDocument _gameUI;
    [SerializeField] UIDocument _gameOverUI;
    [SerializeField] AudioSource _buttonSound;
    [SerializeField] AudioSource _mainMenuMusic;
    private Button _restartButton;
    private Button _mainMenuButton;
    private Button _muteButton;
    private StyleColor _muteColor;
    private static GameUI _instance;
    public static GameUI Instance => _instance;

    private void Awake()
    {
        _restartButton = _gameOverUI.rootVisualElement.Q<Button>("RestartButton");
        _mainMenuButton = _gameOverUI.rootVisualElement.Q<Button>("MainMenuButton");
        _muteButton = _gameOverUI.rootVisualElement.Q<Button>("MuteButton");
    }
    private void Start()
    {
        _instance = this;
        _muteColor = _muteButton.style.backgroundColor;
        _restartButton.clicked += RestartGame;
        _mainMenuButton.clicked += ReturnToMainMenu;
        _muteButton.clicked += MuteMusic;
        _gameOverUI.rootVisualElement.visible = false;
    }
    private void RestartGame()
    {
        _buttonSound.Play();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private void ReturnToMainMenu()
    {
        _buttonSound.Play();
        SceneManager.LoadScene("MainMenu");
    }
    private void MuteMusic()
    {
        if (_mainMenuMusic.volume != 0)
        {
            _mainMenuMusic.volume = 0;
            _muteButton.style.backgroundColor = Color.gray;
        }
        else
        {
            _mainMenuMusic.volume = 0.1f;
            _muteButton.style.backgroundColor = _muteColor;
        }
    }

    public void SwitchRestartUI(bool state)
    {
        _gameOverUI.rootVisualElement.visible = state;
    }
}
