using UnityEngine;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class CreditsScroll : MonoBehaviour
{
    [Tooltip("Скорость прокрутки в пикселях за секунду")]
    public float scrollSpeed = 50f;

    [Tooltip("Направление: true = вниз, false = вверх (как в кино)")]
    public bool scrollDown = true;

    [Tooltip("Автоматически отключить скрипт, когда текст полностью уйдёт за экран")]
    public bool autoDisable = true;

    private RectTransform rectTransform;
    private float scrollDirection;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        scrollDirection = scrollDown ? -1f : 1f; // -1 = вниз, +1 = вверх
    }

    void Update()
    {
        // Двигаем anchoredPosition (не localPosition, чтобы не ломать UI-якоря)
        rectTransform.anchoredPosition += Vector2.down * scrollDirection * scrollSpeed * Time.deltaTime;

        // Опционально: остановка, когда текст полностью ушёл
        if (autoDisable)
        {
            float textHeight = rectTransform.rect.height;
            float panelTop = rectTransform.parent.GetComponent<RectTransform>().rect.yMax;
            
            bool isOffScreen = scrollDown 
                ? rectTransform.anchoredPosition.y < panelTop - textHeight 
                : rectTransform.anchoredPosition.y > panelTop + textHeight;

            if (isOffScreen)
                enabled = false;
        }
    }
}