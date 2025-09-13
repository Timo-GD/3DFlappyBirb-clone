using UnityEngine;
using UnityEngine.UIElements;

public class BirdScore : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDoc;
    private static BirdScore _instance;
    public static BirdScore Instance => _instance;
    private Label _scoreLabel;
    private int _score;
    private void Awake()
    {
        _scoreLabel = _uiDoc.rootVisualElement.Q<Label>("ScoreLabel");
    }
    private void Start()
    {
        _score = 0;
        _instance = this;
    }
    public void UpdateScore()
    {
        _score++;
        _scoreLabel.text = "Score: " + _score;
    }
}
