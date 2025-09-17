using UnityEngine;

public class ChallengeChecker : MonoBehaviour
{
    private static ChallengeChecker _instance;
    public static ChallengeChecker Instance => _instance;

    private void Start()
    {
        _instance = this;
    }

    public void CheckChallenge(int number)
    {
        switch (number)
        {
            case 1:
                if (BirdScore.Instance.Distance >= 500 && BirdScore.Instance.Score <= 0 && PlayerPrefs.GetInt("ChallengeOne") != 1)
                    PlayerPrefs.SetInt("ChallengeOne", 1);
                break;
            case 2:
                if (BirdScore.Instance.Distance <= 200 && BirdScore.Instance.Score >= 10 && PlayerPrefs.GetInt("ChallengeTwo") != 1)
                    PlayerPrefs.SetInt("ChallengeTwo", 1);
                break;
            case 3:
                if (BirdScore.Instance.Score >= 50 && PlayerPrefs.GetInt("ChallengeThree") != 1)
                    PlayerPrefs.SetInt("ChallengeThree", 1);
                break;
            case 4:
                if (BirdScore.Instance.Distance >= 1000 && PlayerPrefs.GetInt("ChallengeFourth") != 1)
                    PlayerPrefs.SetInt("ChallengeFourth", 1);
                break;
        }
    }
}
