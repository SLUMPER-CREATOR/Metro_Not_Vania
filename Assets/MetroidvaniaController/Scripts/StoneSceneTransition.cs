using UnityEngine;
using UnityEngine.SceneManagement;

public class StoneSceneTransition : MonoBehaviour
{
    [Tooltip("Имя сцены, куда переходить при разрушении камня")]
    public string targetSceneName = "NextLevel";

    // Срабатывает ровно один раз: когда объект полностью удалён из игры
    private void OnDestroy()
    {
        if (!Application.isPlaying) return;
        
        // Проверяем, что удалился именно этот камень (на всякий случай)
        if (gameObject.CompareTag("Enemy") || name.Contains("Crystal"))
        {
            SceneManager.LoadScene(targetSceneName, LoadSceneMode.Single);
        }
    }
}