using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StageSelectButton : MonoBehaviour, ISelectHandler
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Image stageImage;

    private ScrollRect scrollRect;

    public void Bind(StageData stage, ScrollRect stageScrollRect, UnityAction onSelected)
    {
        scrollRect = stageScrollRect;
        label.text = stage.DisplayName;
        stageImage.sprite = stage.StageImage;
        stageImage.gameObject.SetActive(stage.StageImage != null);
        if (stage.StageImage != null)
        {
            label.rectTransform.anchorMax = new Vector2(1f, 0.3f);
        }

        button.onClick.AddListener(onSelected);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (scrollRect == null)
            return;

        RectTransform viewport = scrollRect.viewport;
        Rect view = viewport.rect;
        float overflow = scrollRect.content.rect.width - view.width;
        if (overflow <= 0f)
            return;

        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, transform);
        float offset = view.xMin - bounds.min.x;
        if (offset <= 0f)
            offset = Mathf.Min(0f, view.xMax - bounds.max.x);

        if (offset != 0f)
        {
            scrollRect.StopMovement();
            scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(
                scrollRect.horizontalNormalizedPosition - offset / overflow);
        }
    }
}
