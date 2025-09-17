using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    [SerializeField] UIDocument _gameUI;
    [SerializeField] UIDocument _gameOverUI;
    [SerializeField] AudioSource _buttonSound;
    private Button _restartButton;
    private Button _mainMenuButton;
    private static GameUI _instance;
    public static GameUI Instance => _instance;

    private void Awake()
    {
        _restartButton = _gameOverUI.rootVisualElement.Q<Button>("RestartButton");
        _mainMenuButton = _gameOverUI.rootVisualElement.Q<Button>("MainMenuButton");
    }
    private void Start()
    {
        _instance = this;
        _restartButton.clicked += RestartGame;
        _mainMenuButton.clicked += ReturnToMainMenu;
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

    public void SwitchRestartUI(bool state)
    {
        _gameOverUI.rootVisualElement.visible = state;
    }
}
