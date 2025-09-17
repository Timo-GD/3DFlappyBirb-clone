using UnityEngine;
using UnityEngine.UIElements;

public class ChallengeUI : MonoBehaviour
{
    private UIDocument _uiD;
    private Button _returnButton;
    private Label _challengeOne;
    private Label _challengeTwo;
    private Label _challengeThree;
    private Label _challengeFour;

    private static ChallengeUI _instance;
    public static ChallengeUI Instance => _instance;

    private void Awake()
    {
        _uiD = GetComponent<UIDocument>();
        _returnButton = _uiD.rootVisualElement.Q<Button>("ReturnButton");
        _challengeOne = _uiD.rootVisualElement.Q<Label>("ChallengeOne");
        _challengeTwo = _uiD.rootVisualElement.Q<Label>("ChallengeTwo");
        _challengeThree = _uiD.rootVisualElement.Q<Label>("ChallengeThree");
        _challengeFour = _uiD.rootVisualElement.Q<Label>("ChallengeFour");
    }
    private void Start()
    {
        _instance = this;
        _uiD.rootVisualElement.visible = false;
        _returnButton.clicked += SwitchToMenu;
    }
    private void SwitchToMenu()
    {
        _uiD.rootVisualElement.visible = false;
        MenuUI.Instance.EnableUI();
    }
    private void CheckChallenges()
    {
        return;
    }

    public void EnableUI()
    {
        _uiD.rootVisualElement.visible = true;
        CheckChallenges();
    }
}
