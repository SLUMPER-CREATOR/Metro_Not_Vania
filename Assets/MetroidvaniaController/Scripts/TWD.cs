using UnityEngine;
using UnityEngine.SceneManagement;

public class DestroyAndLoadScene : MonoBehaviour
{
    [Tooltip("Название сцены для перехода (должна быть добавлена в Build Settings)")]
    public string targetSceneName = "NextLevel";

    // Вызывается автоматически при уничтожении объекта
    private void OnDestroy()
    {
        // Загружаем сцену только во время работы игры
        if (Application.isPlaying)
        {
            SceneManager.LoadScene(targetSceneName);
        }
    }
}