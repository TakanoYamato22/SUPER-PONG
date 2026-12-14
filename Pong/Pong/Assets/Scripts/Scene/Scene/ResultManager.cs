using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameStartManager gameStartManager;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button stageSelectButton;

    private bool isLeaving;

    private bool CanRetry => GameSettings.LastMatchResult?.Stage != null &&
        GameSettings.LastMatchResult.Stage == GameSettings.SelectedStage && gameStartManager != null;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        resultText.text = GameSettings.LastMatchResult?.GetDisplayText() ?? "NO RESULT";
        retryButton.interactable = CanRetry;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject((CanRetry ? retryButton : stageSelectButton).gameObject);
    }

    public void Retry()
    {
        if (!isLeaving && CanRetry)
            isLeaving = gameStartManager.TryStartGame();
    }

    public void LoadStageSelect()
    {
        if (isLeaving || !SceneTransition.TryLoad("Assets/Scenes/StageSelectScene.unity", this))
            return;

        isLeaving = true;
        GameSettings.ResetMatchSelections();
    }

    public void LoadTitle()
    {
        if (isLeaving || !SceneTransition.TryLoad("Assets/Scenes/TitleScene.unity", this))
            return;

        isLeaving = true;
        GameSettings.ResetSession();
    }
}
