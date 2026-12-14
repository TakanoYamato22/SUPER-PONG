using UnityEngine;

public class ModeSelectMenu : MonoBehaviour
{
    public void SelectVS()
    {
        SelectMode(GameMode.VS);
    }

    public void SelectBoss()
    {
        SelectMode(GameMode.BOSS);
    }

    private void SelectMode(GameMode mode)
    {
        if (!SceneTransition.TryLoad("Assets/Scenes/StageSelectScene.unity", this))
            return;

        GameSettings.gameMode = mode;
        GameSettings.ClearStageSelection();
    }

    public void BackToTitle()
    {
        SceneTransition.TryLoad("Assets/Scenes/TitleScene.unity", this);
    }
}
