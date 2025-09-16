using UnityEngine;
using UnityEngine.UIElements;

public class BirdScore : MonoBehaviour
{
    [SerializeField] private UIDocument _uiDoc;
    private static BirdScore _instance;
    public static BirdScore Instance => _instance;
    private Label _scoreLabel;
    private Label _distanceLabel;
    private float _elapsedTime;
    private int _score;
    private int _distance;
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
    }
    public void UpdateScore()
    {
        _score++;
        _scoreLabel.text = "Score: " + _score;
    }
    public void UpdateHighScore()
    {
        if(_distance > PlayerPrefs.GetInt("Highscore"))
            PlayerPrefs.SetInt("Highscore", _score);
    }
    public void UpdateFarthestDistance()
    {
        if(_distance > PlayerPrefs.GetInt("FarthestDistance"))
            PlayerPrefs.SetInt("FarthestDistance", _distance);
    }
}
