using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

[RequireComponent(typeof(RectTransform))]
public class CreditsScrollThenTheTextEnd : MonoBehaviour
{
    [Header("📜 Прокрутка")]
    public float scrollSpeed = 50f;
    public bool scrollDown = true;

    [Header("🚪 Переход в сцену")]
    public string targetSceneName = "MainMenu";
    public float transitionDelay = 1.5f;

    private RectTransform rectTransform;
    private RectTransform parentRect;
    private float startY;
    private bool hasTriggered = false;
    private float scrollDirection;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        Transform parent = rectTransform.parent;
        parentRect = parent != null ? parent.GetComponent<RectTransform>() : null;
        
        scrollDirection = scrollDown ? -1f : 1f; // -1 = вниз, +1 = вверх
        startY = rectTransform.anchoredPosition.y;
    }

    void Update()
    {
        if (hasTriggered) return;

        // 1. Двигаем текст
        rectTransform.anchoredPosition += new Vector2(0, scrollDirection) * scrollSpeed * Time.deltaTime;

        // 2. Проверяем, ушёл ли текст полностью за видимую область
        if (IsCompletelyOffScreen())
        {
            hasTriggered = true;
            StartCoroutine(LoadSceneAfterDelay());
            return;
        }

        // 3. Пропуск титров (Space / Esc / ЛКМ)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(0))
        {
            hasTriggered = true;
            StopAllCoroutines();
            SceneManager.LoadScene(targetSceneName);
        }
    }

    bool IsCompletelyOffScreen()
    {
        float currentY = rectTransform.anchoredPosition.y;
        float textHeight = rectTransform.rect.height;
        float parentHeight = parentRect != null ? parentRect.rect.height : Screen.height;
        
        // Расстояние, которое нужно пройти тексту, чтобы полностью исчезнуть из "окна"
        float totalDistance = textHeight + parentHeight;
        float scrolledDistance = Mathf.Abs(currentY - startY);

        return scrolledDistance >= totalDistance;
    }

    IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(transitionDelay);

        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogError("[CreditsScroll] В Inspector не указано имя целевой сцены!");
            yield break;
        }

        SceneManager.LoadScene(targetSceneName);
    }
}