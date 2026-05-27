using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(RectTransform))]
public class CreditsController : MonoBehaviour
{
    [Header("📜 Настройки титров")]
    [Tooltip("Скорость прокрутки (пикселей/сек)")]
    public float scrollSpeed = 60f;
    
    [Tooltip("true = вниз, false = вверх")]
    public bool scrollDown = true;

    [Header("⏱ Автозакрытие")]
    [Tooltip("Задержка в секундах после ухода текста за экран")]
    public float quitDelay = 2f;

    [Header("⌨️ Горячие клавиши")]
    [Tooltip("Клавиша для мгновенного закрытия игры")]
    public KeyCode quitKey = KeyCode.Escape;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private float startY;
    private float textHeight;
    private bool hasTriggered = false;
    private bool isInitialized = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = rectTransform.parent as RectTransform;

        // Принудительно рассчитываем высоту текста до начала прокрутки
        TMP_Text tmpText = GetComponent<TMP_Text>();
        if (tmpText != null)
            tmpText.ForceMeshUpdate();

        textHeight = rectTransform.rect.height;
        startY = rectTransform.anchoredPosition.y;
        isInitialized = true;

        Debug.Log($"[Credits] Инициализировано. Высота текста: {textHeight:F1}");
    }

    void Update()
    {
        if (!isInitialized || hasTriggered) return;

        // 1. Прокрутка
        float direction = scrollDown ? -1f : 1f; // -1 = вниз (Y уменьшается)
        rectTransform.anchoredPosition += new Vector2(0, direction) * scrollSpeed * Time.deltaTime;

        // 2. Проверка: текст полностью ушёл за видимую область?
        if (IsTextOffScreen())
        {
            hasTriggered = true;
            StartCoroutine(QuitAfterDelay());
            return;
        }

        // 3. Горячая клавиша
        if (Input.GetKeyDown(quitKey))
        {
            hasTriggered = true;
            StopAllCoroutines();
            QuitGame();
        }
    }

    bool IsTextOffScreen()
    {
        if (parentRect == null) return false;

        float currentY = rectTransform.anchoredPosition.y;
        float parentHeight = parentRect.rect.height;
        float totalDistance = textHeight + parentHeight;
        float scrolledDistance = Mathf.Abs(currentY - startY);

        return scrolledDistance >= totalDistance;
    }

    IEnumerator QuitAfterDelay()
    {
        yield return new WaitForSeconds(quitDelay);
        QuitGame();
    }

    void QuitGame()
    {
        #if UNITY_EDITOR
            // В редакторе Application.Quit() не работает, останавливаем Play Mode
            UnityEditor.EditorApplication.isPlaying = false;
            Debug.Log("🎬 Титры завершены. Остановка в редакторе.");
        #else
            // В скомпилированном билде закрываем приложение
            Application.Quit();
            Debug.Log("🎬 Приложение закрыто.");
        #endif
    }
}