using UnityEngine;
using UnityEngine.UIElements;

public class ChallengeUI : MonoBehaviour
{
    private UIDocument _uiD;
    private Button _returnButton;

    private static ChallengeUI _instance;
    public static ChallengeUI Instance => _instance;

    private void Awake()
    {
        _uiD = GetComponent<UIDocument>();
        _returnButton = _uiD.rootVisualElement.Q<Button>("ReturnButton");
    }
    private void Start()
    {
        _instance = this;
        _uiD.enabled = false;
        _returnButton.clicked += SwitchToMenu;
    }
    private void SwitchToMenu()
    {
        MenuUI.Instance.EnableUI();
        _uiD.enabled = false;
    }

    public void EnableUI()
    {
        _uiD.enabled = true;
    }
}
