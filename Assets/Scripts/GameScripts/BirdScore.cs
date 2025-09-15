using UnityEngine;
using UnityEngine.UIElements;

public class BirdScore : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDoc;
    private static BirdScore _instance;
    public static BirdScore Instance => _instance;
    private Label _scoreLabel;
    private Label _distanceLabel;
    private int _score;
    private int _distance;
    private float _elapsedTime;
    private void Awake()
    {
        _scoreLabel = _uiDoc.rootVisualElement.Q<Label>("ScoreLabel");
        _distanceLabel = _uiDoc.rootVisualElement.Q<Label>("DistanceLabel");
    }
    private void Start()
    {
        _score = 0;
        _distance = 0;
        _instance = this;
    }
    private void FixedUpdate()
    {
        if (BirdCollision.Instance.IsDead || !GameManager.Instance.IsPlayable)
            return;
        _elapsedTime += Time.deltaTime;
        _distance = Mathf.FloorToInt(_elapsedTime * 5);
        _distanceLabel.text = "Distance: " + _distance;
        Debug.Log(_distance);
    }
    public void UpdateScore()
    {
        _score++;
        _scoreLabel.text = "Score: " + _score;
    }
}
