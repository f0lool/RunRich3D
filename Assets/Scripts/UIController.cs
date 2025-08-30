using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIController : MonoBehaviour
{
    [SerializeField] private Button _startGameButton;
    [SerializeField] private GameObject _startMenuPanel;
    [SerializeField] private GameObject _runGameUI;
    [SerializeField] private TMP_Text _scoreText;

    private static UIController instance;

    public Button StartGameButton { get { return _startGameButton; } }
    public static UIController Instance { get { return instance; } }
    public TMP_Text ScoreText => _scoreText;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartRun()
    {
        _startMenuPanel.SetActive(false);
        _runGameUI.SetActive(true);
    }
}
