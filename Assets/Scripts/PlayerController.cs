using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using static UnityEditor.PlayerSettings;

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _forwardSpeed = 5f;
    [SerializeField] private float _sensitivity = 0.1f;
    [SerializeField] private float _laneWidth = 4f;

    [Header("Rotation Settings")]
    [SerializeField] private float _maxTiltAngle = 15f;
    [SerializeField] private float _rotationSpeed = 5f;

    [Header("Skins")]
    [SerializeField] private GameObject _poorSkin;
    [SerializeField] private GameObject _middleSkin;
    [SerializeField] private GameObject _cocktailSkin;
    [SerializeField] private GameObject _casualSkin;
    [SerializeField] private GameObject _buisnesSkin;
    [SerializeField] private GameObject _blingSkin;

    [SerializeField] private CoinPopupText _popupTextPrefab;
    [SerializeField] private ParticleSystem _positivePopupVFX;
    [SerializeField] private ParticleSystem _negativePopupVFX;
    [SerializeField] private GameObject _runPlayerHUD;
    [SerializeField] private TMP_Text _nameOfState;
    [SerializeField] private Image _stateBar;

    private Vector3 _popupOffset = new Vector3(0.7f, 1, 0);
    private Animator _animator;
    private bool _isGameRunning = false;
    private Vector2 _mouseDelta;
    private Mouse _mouse;
    private float _targetRotationY;

    private Quaternion targetRotation = Quaternion.identity;
    private Vector3 targetDirection = Vector3.forward;
    private bool isTurning = false;
    private float currentLanePosition = 0f; // -1 to 1 (left to right)

    private float _currentXPosition;

    // Основная позиция движения (без бокового смещения)
    private Vector3 _basePosition;
    private float _currentTurnAngle = 0f;

    private void Start()
    {
        _mouse = Mouse.current;
        targetDirection = Vector3.forward;
        targetRotation = Quaternion.identity;
        _basePosition = transform.position;

        _animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (!_isGameRunning) return;

        HandleMouseInput();
        ApplyMovement();
        ApplyTiltRotation();

        // Двигаем базовую позицию вперед
        _basePosition += targetDirection * _forwardSpeed * Time.deltaTime;

        // Обновляем финальную позицию
        UpdateFinalPosition();
    }

    private void ApplyMovement()
    {
        Vector3 targetPosition = new Vector3(
            _currentXPosition,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            10f * Time.deltaTime
        );
    }

    private void HandleMouseInput()
    {
        if (_mouse == null) return;

        if (_mouse.leftButton.isPressed)
        {
            _mouseDelta = _mouse.delta.ReadValue();
            currentLanePosition += _mouseDelta.x * _sensitivity;
            currentLanePosition = Mathf.Clamp(currentLanePosition, -1f, 1f);
            _targetRotationY = Mathf.Clamp(_mouseDelta.x * 0.5f, -_maxTiltAngle, _maxTiltAngle);
        }
        else
        {
            _targetRotationY = Mathf.Lerp(_targetRotationY, 0f, _rotationSpeed * Time.deltaTime);
        }
    }

    private void UpdateFinalPosition()
    {
        // Получаем правое направление относительно текущего направления движения
        Vector3 rightDirection = Vector3.Cross(Vector3.up, targetDirection).normalized;

        // Рассчитываем боковое смещение
        Vector3 lateralOffset = rightDirection * (currentLanePosition * (_laneWidth / 2f));

        // Финальная позиция = базовая позиция + боковое смещение
        Vector3 finalPosition = _basePosition + lateralOffset;

        // Плавное перемещение
        transform.position = Vector3.Lerp(transform.position, finalPosition, 10f * Time.deltaTime);
    }

    private void ApplyTiltRotation()
    {
        Quaternion mouseRotation = Quaternion.Euler(0f, _targetRotationY, 0f);
        Quaternion finalRotation = targetRotation * mouseRotation;

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            finalRotation,
            _rotationSpeed * Time.deltaTime
        );
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PositiveBonus"))
        {
            var amount = Random.Range(2, 12);
            GameController.Instance.ChangeAmountScore(amount);
            var popup = Instantiate(_popupTextPrefab, gameObject.transform);
            popup.Setup(amount, transform.position + _popupOffset);
            AudioController.Instance.PlayPositivePickupAudio();
            _positivePopupVFX.Play();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("NegativeBonus"))
        {
            GameController.Instance.ChangeAmountScore(-20);
            var popup = Instantiate(_popupTextPrefab, gameObject.transform);
            popup.Setup(-20, transform.position + _popupOffset);
            AudioController.Instance.PlayNegativePickupAudio();
            _negativePopupVFX.Play();
            Destroy(other.gameObject);
        }

        if (other.CompareTag("TurnRight") || other.CompareTag("TurnLeft"))
        {
            bool turnRight = other.CompareTag("TurnRight");
            StartTurn(turnRight);
            other.gameObject.SetActive(false);
        }

        if (other.CompareTag("Flags"))
        {
            other.gameObject.GetComponent<Animator>().SetTrigger("IsActive");
            AudioController.Instance.PlayFlagsActivateAudio();
        }

        if (other.CompareTag("GoodDoor"))
        {
            GameController.Instance.ChangeAmountScore(20);
            var popup = Instantiate(_popupTextPrefab, gameObject.transform);
            popup.Setup(20, transform.position + _popupOffset);
            AudioController.Instance.PlayPositivePickupAudio();
            _positivePopupVFX.Play();
            Destroy(other.gameObject);
        } else if (other.CompareTag("BadDoor"))
        {
            GameController.Instance.ChangeAmountScore(-20);
            var popup = Instantiate(_popupTextPrefab, gameObject.transform);
            popup.Setup(-20, transform.position + _popupOffset);
            AudioController.Instance.PlayNegativePickupAudio();
            _negativePopupVFX.Play();
            Destroy(other.gameObject);
        }
    }

    public void ChangeState(int score)
    {
        _stateBar.fillAmount = (float)score / 140f;

        switch (score)
        {
            case < 40:
                DisableAllSkins();
                _poorSkin.SetActive(true);
                break;
            case < 70:
                _stateBar.color = Color.red;
                _nameOfState.color = Color.red;
                _nameOfState.text = "БЕДНЫЙ";
                DisableAllSkins();
                _casualSkin.SetActive(true);
                break;
            case < 100:
                _stateBar.color = Color.yellow;
                _nameOfState.color = Color.yellow;
                _nameOfState.text = "СОСТОЯТЕЛЬНЫЙ";
                DisableAllSkins();
                _middleSkin.SetActive(true);
                break;
            case > 100:
                _stateBar.color = Color.green;
                _nameOfState.color = Color.green;
                _nameOfState.text = "БОГАТЫЙ";
                DisableAllSkins();
                _blingSkin.SetActive(true);
                break;
        }
    }

    private void DisableAllSkins()
    {
        _poorSkin.SetActive(false);
        _blingSkin.SetActive(false);
        _buisnesSkin.SetActive(false);
        _casualSkin.SetActive(false);
        _cocktailSkin.SetActive(false);
        _middleSkin.SetActive(false);
    }

    public void StartTurn(bool turnRight)
    {
        if (isTurning) return;
        isTurning = true;

        float turnAngle = turnRight ? 90f : -90f;
        _currentTurnAngle += turnAngle;

        targetDirection = Quaternion.Euler(0f, turnAngle, 0f) * targetDirection;
        targetRotation = Quaternion.LookRotation(targetDirection);

        Vector3 turnOffset = targetDirection * 2f; 
        _basePosition = transform.position - turnOffset;

        currentLanePosition = 0f;

        isTurning = false;
    }

    public void StartRunning()
    {
        _isGameRunning = true;
        _runPlayerHUD.SetActive(true);
        _animator.SetTrigger("IsSadWalk");
    }

    public void StopRunning() => _isGameRunning = false;
}