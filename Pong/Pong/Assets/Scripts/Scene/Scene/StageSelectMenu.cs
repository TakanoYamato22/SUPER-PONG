using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StageSelectMenu : MonoBehaviour
{
    [SerializeField] private StageCatalog catalog;
    [SerializeField] private StageSelectButton stageButtonPrefab;
    [SerializeField] private ScrollRect stageList;
    [SerializeField] private TMP_Text emptyMessage;
    [SerializeField] private Button backButton;

    private readonly List<StageData> visibleStages = new List<StageData>();
    private bool isLoading;

    private void Start()
    {
        GameObject firstSelected = backButton != null ? backButton.gameObject : null;

        if (catalog == null || stageButtonPrefab == null || stageList == null ||
            stageList.content == null || stageList.viewport == null)
        {
            Debug.LogError("ステージ一覧のカタログ、ボタンPrefab、またはScroll Rectの参照が設定されていません。", this);
        }
        else
        {
            foreach (StageData stage in catalog.Stages)
            {
                if (stage == null || !stage.IsPublished || stage.GameMode != GameSettings.gameMode)
                    continue;

                visibleStages.Add(stage);
                int stageNumber = visibleStages.Count;
                StageSelectButton button = Instantiate(stageButtonPrefab, stageList.content);
                button.Bind(stage, stageList, () => SelectStage(stageNumber));
                if (stageNumber == 1 || stage == GameSettings.SelectedStage)
                    firstSelected = button.gameObject;
            }

            Canvas.ForceUpdateCanvases();
            stageList.horizontalNormalizedPosition = 0f;
        }

        if (emptyMessage != null)
            emptyMessage.gameObject.SetActive(visibleStages.Count == 0);

        if (EventSystem.current != null && firstSelected != null)
            EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    // Inspectorの旧ボタンと同じく、画面に表示された順の1始まり。
    public void SelectStage(int stageNumber)
    {
        if (isLoading)
            return;

        if (stageNumber < 1 || stageNumber > visibleStages.Count)
        {
            Debug.LogError($"選択できるステージ番号ではありません。番号: {stageNumber}", this);
            return;
        }

        StageData stage = visibleStages[stageNumber - 1];
        if (stage == null || !stage.IsPublished || stage.GameMode != GameSettings.gameMode)
        {
            Debug.LogError("現在のモードではこのステージを選択できません。", this);
            return;
        }

        if (!SceneTransition.TryLoad("Assets/Scenes/CharacterSelectScene.unity", this))
            return;

        if (stage != GameSettings.SelectedStage)
        {
            GameSettings.ResetCharacterSelections();
            GameSettings.ResetItemSelections();
        }
        GameSettings.SetSelectedStage(stage, stageNumber);
        isLoading = true;
    }
}
