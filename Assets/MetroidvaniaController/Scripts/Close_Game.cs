using UnityEngine;

public class QuitGameOnKeyPress : MonoBehaviour
{
    [Tooltip("Клавиша для выхода из игры (по умолчанию Escape)")]
    public KeyCode quitKey = KeyCode.Escape;

    private void Update()
    {
        if (Input.GetKeyDown(quitKey))
        {
            ExitGame();
        }
    }

    private void ExitGame()
    {
#if UNITY_EDITOR
        // В редакторе Unity останавливаем режим Play
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        // В билде полностью закрываем приложение
        Application.Quit();
#endif
    }
}