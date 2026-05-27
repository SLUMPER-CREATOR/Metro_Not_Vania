using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AsyncSceneTeleporter : MonoBehaviour
{
    public string targetSceneName;
    public string playerTag = "Player";
    
    // Опционально: объект-затемнение или UI-панель
    public GameObject loadingPanel; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            StartCoroutine(LoadSceneAsync());
        }
    }

    private IEnumerator LoadSceneAsync()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        operation.allowSceneActivation = false; // Ждём полной загрузки

        while (!operation.isDone)
        {
            // Можно добавить прогресс-бар: operation.progress
            if (operation.progress >= 0.9f)
            {
                // Загрузка завершена, можно включать сцену
                operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}