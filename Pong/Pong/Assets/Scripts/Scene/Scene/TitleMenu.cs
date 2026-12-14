using UnityEngine;
using UnityEngine.EventSystems;

public class TitleMenu : MonoBehaviour
{
    private void Start()
    {
        EventSystem events = EventSystem.current;
        if (events != null && events.currentSelectedGameObject == null)
            events.SetSelectedGameObject(events.firstSelectedGameObject);
    }

    public void Select1P()
    {
        SelectPlayers(1);
    }

    public void Select2P()
    {
        SelectPlayers(2);
    }

    private void SelectPlayers(int count)
    {
        if (!SceneTransition.TryLoad("Assets/Scenes/ModeSelectScene.unity", this))
            return;

        GameSettings.ResetSession();
        GameSettings.playerCount = count;
    }

    public void QuitGame()
    {
        if (!SceneTransition.IsLoading)
            Application.Quit();
    }
}
