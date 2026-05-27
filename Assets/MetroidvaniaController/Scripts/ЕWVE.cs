using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class TeleportOnVideoEnd : MonoBehaviour
{
    [Tooltip("Компонент VideoPlayer (если оставить пустым, найдётся автоматически)")]
    public VideoPlayer videoPlayer;

    [Tooltip("Точное имя сцены для перехода (обязательно добавьте в Build Settings!)")]
    public string targetSceneName = "NextScene";

    private void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer == null)
        {
            Debug.LogError("TeleportOnVideoEnd: Компонент VideoPlayer не найден на этом объекте!");
            return;
        }

        // Подписываемся на событие окончания видео
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (Application.isPlaying)
            SceneManager.LoadScene(targetSceneName);
    }

    private void OnDestroy()
    {
        // Отписываемся, чтобы избежать ошибок при перезагрузке сцен
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoFinished;
    }
}