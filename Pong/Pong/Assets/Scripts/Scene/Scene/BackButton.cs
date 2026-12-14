using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BackButton : MonoBehaviour
{
    [SerializeField] private Button button;

    private void Start()
    {
        EventSystem events = EventSystem.current;
        if (events != null && events.currentSelectedGameObject == null)
            events.SetSelectedGameObject(events.firstSelectedGameObject);
    }

    private void Update()
    {
        if (button != null && button.isActiveAndEnabled && button.IsInteractable() && Input.GetButtonDown("Cancel"))
            button.onClick.Invoke();
    }

    public void BackToTitle()
    {
        SceneTransition.TryLoad("Assets/Scenes/TitleScene.unity", this);
    }

    public void BackToModeSelect()
    {
        SceneTransition.TryLoad("Assets/Scenes/ModeSelectScene.unity", this);
    }

    public void BackToStageSelect()
    {
        SceneTransition.TryLoad("Assets/Scenes/StageSelectScene.unity", this);
    }

    public void BackToCharacterSelect()
    {
        SceneTransition.TryLoad("Assets/Scenes/CharacterSelectScene.unity", this);
    }

    public void BackToItemSelect()
    {
        SceneTransition.TryLoad("Assets/Scenes/ItemSelectScene.unity", this);
    }
}
