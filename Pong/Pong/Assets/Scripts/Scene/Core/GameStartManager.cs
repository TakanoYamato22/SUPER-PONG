using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    private bool isLoading;

    public void StartGame()
    {
        TryStartGame();
    }

    public bool TryStartGame()
    {
        if (isLoading)
            return false;

        StageData stage = GameSettings.SelectedStage;
        if (stage == null)
        {
            Debug.LogError("ステージが選択されていません。", this);
            return false;
        }

        if (stage.GameMode != GameSettings.gameMode)
        {
            Debug.LogError($"ステージ「{stage.DisplayName}」は現在のモード（{GameSettings.gameMode}）に対応していません。", this);
            return false;
        }

        if (!stage.IsPublished)
        {
            Debug.LogError($"ステージ「{stage.DisplayName}」は公開されていません。", this);
            return false;
        }

        string scenePath = stage.ScenePath;
        if (string.IsNullOrWhiteSpace(scenePath))
        {
            Debug.LogError($"ステージ「{stage.DisplayName}」にシーンが設定されていません。", this);
            return false;
        }

        if (!SceneTransition.TryLoad(scenePath, this))
            return false;

        isLoading = true;
        GameSettings.ResetMatchState();
        Time.timeScale = 1f;
        return true;
    }
}
