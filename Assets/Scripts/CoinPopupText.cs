using System.Collections;
using TMPro;
using UnityEngine;

public class CoinPopupText : MonoBehaviour
{
    public TextMeshProUGUI popupText; // Ссылка на TextMeshPro
    public float moveSpeed = 0.7f;      // Скорость всплытия
    public float fadeSpeed = 1f;      // Скорость исчезновения
    public float lifeTime = 2f;       // Время жизни

    private Vector3 initialPosition;
    private Color initialColor;

    private Color _negativeBonus = Color.red;
    private Color _positiveBonus = Color.green;

    void Start()
    {
        initialPosition = transform.position;
        initialColor = popupText.color;
        StartCoroutine(AnimatePopup());
    }

    private IEnumerator AnimatePopup()
    {
        float timer = 0f;

        while (timer < lifeTime)
        {
            // Двигаем текст вверх
            transform.position = initialPosition + Vector3.up * timer * moveSpeed;

            // Постепенно делаем текст прозрачным
            float alpha = Mathf.Lerp(1f, 0f, timer / lifeTime);
            popupText.color = new Color(initialColor.r, initialColor.g, initialColor.b, alpha);

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject); // Уничтожаем объект после анимации
    }

    // Метод для установки значения и позиции
    public void Setup(int value, Vector3 worldPosition)
    {
        if(value > 0)
        {
            popupText.text = "+" + value;
            initialColor = _positiveBonus;
            popupText.color = _positiveBonus;
        }   
        else
        {
            popupText.text = "-" + -value;
            initialColor = _negativeBonus;
            popupText.color = _negativeBonus;
        }
            
        transform.position = worldPosition;
    }
}
