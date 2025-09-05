using UnityEngine;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    [SerializeField] UIDocument _gameUI;
    private static GameUI _instance;
    public static GameUI Instance => _instance;

    private void Start()
    {
        _instance = this;
        _gameUI.rootVisualElement.Q<Label>("RestartLabel").text = "";
    }

    public void EnableRestartText()
    {
        _gameUI.rootVisualElement.Q<Label>("RestartLabel").text = "Restart";
    }
}
