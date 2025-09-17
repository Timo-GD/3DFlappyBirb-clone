using UnityEngine;
using UnityEngine.UIElements;

public class BirdScore : MonoBehaviour
{
    [SerializeField] private UIDocument _gameuiDoc;
    [SerializeField] private UIDocument _restartuiDoc;
    [SerializeField] private AudioSource _pointUpAudio;
    private static BirdScore _instance;
    public static BirdScore Instance => _instance;
    private Label _scoreLabel;
    private Label _distanceLabel;
    private Label _highScore;
    private Label _furthests;
    private float _elapsedTime;
    private int _score;
    public int Score => _score;
    private int _distance;
    public int Distance => _distance;
    private void Awake()
    {
        _scoreLabel = _gameuiDoc.rootVisualElement.Q<Label>("ScoreLabel");
        _distanceLabel = _gameuiDoc.rootVisualElement.Q<Label>("DistanceLabel");
        _highScore = _restartuiDoc.rootVisualElement.Q<Label>("HighScore");
        _furthests = _restartuiDoc.rootVisualElement.Q<Label>("FurthestsDistance");
    }
    private void Start()
    {
        _score = 0;
        _distance = 0;
        _instance = this;
        if (PlayerPrefs.GetInt("Highscore") != null)
            UpdateHighScore();
        if (PlayerPrefs.GetInt("FurthestDistance") != null)
            UpdateFarthestDistance();
    }
    private void FixedUpdate()
    {
        if (BirdCollision.Instance.IsDead || !GameManager.Instance.IsPlayable)
            return;
        _elapsedTime += Time.deltaTime;
        _distance = Mathf.FloorToInt(_elapsedTime * 5);
        _distanceLabel.text = "Distance: " + _distance;
        ChallengeChecker.Instance.CheckChallenge(1);
    }
    public void UpdateScore()
    {
        _score++;
        _scoreLabel.text = "Score: " + _score;
        _pointUpAudio.Play();
        ChallengeChecker.Instance.CheckChallenge(2);
    }
    public void UpdateHighScore()
    {
        if (_score > PlayerPrefs.GetInt("Highscore"))
            PlayerPrefs.SetInt("Highscore", _score);
        _highScore.text = "HighScore: " + PlayerPrefs.GetInt("Highscore");
        ChallengeChecker.Instance.CheckChallenge(3);
    }
    public void UpdateFarthestDistance()
    {
        if (_distance > PlayerPrefs.GetInt("FurthestDistance"))
            PlayerPrefs.SetInt("FurthestDistance", _distance);
        _furthests.text = "Furthests: " + PlayerPrefs.GetInt("FurthestDistance");
        ChallengeChecker.Instance.CheckChallenge(4);
    }
}
