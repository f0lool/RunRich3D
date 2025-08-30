using UnityEngine;
using UniRx;

public class GameController : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;
    private static GameController instance;

    private ReactiveProperty<int> _scoreInRun = new ReactiveProperty<int>(40);

    public static GameController Instance { get { return instance; } }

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

    private void Start()
    {
        _scoreInRun.Subscribe(_ => UIController.Instance.ScoreText.text = _scoreInRun.Value.ToString()).AddTo(this);
        _scoreInRun.Subscribe(x => _playerController.ChangeState(x));
        UIController.Instance.StartGameButton.onClick.AddListener(() => 
        {
            _playerController.StartRunning();
            UIController.Instance.StartRun();
            _scoreInRun.Value = 40;
        });     
    }

    public void ChangeAmountScore(int amount)
    {
        
        _scoreInRun.Value += amount;
    }
}
