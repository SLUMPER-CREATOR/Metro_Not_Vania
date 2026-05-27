using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class TeleportOnMusicEnd : MonoBehaviour
{
    [Tooltip("Название сцены, указанное в Build Settings")]
    public string nextSceneName = "Scene2";

    [Tooltip("Автоматически воспроизводить музыку при запуске сцены")]
    public bool playOnStart = true;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        // Обязательно отключаем зацикливание, иначе isPlaying никогда не станет false
        audioSource.loop = false; 
    }

    private void Start()
    {
        if (playOnStart && audioSource.clip != null)
        {
            audioSource.Play();
            StartCoroutine(WaitForMusicToEnd());
        }
    }

    private System.Collections.IEnumerator WaitForMusicToEnd()
    {
        // Ждём, пока аудио перестанет воспроизводиться
        yield return new WaitUntil(() => !audioSource.isPlaying);

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            // Загрузка следующей сцены
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogError("❌ Не указано название следующей сцены в инспекторе!");
        }
    }
}