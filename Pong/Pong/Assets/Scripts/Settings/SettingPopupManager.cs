using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingPopupManager : MonoBehaviour
{
    [SerializeField] private GameObject settingPopup;
    [SerializeField] private GameObject firstSelectedUI;
    [SerializeField] private GameObject closedSelectedUI;
    [SerializeField] private Selectable[] titleControls;

    private bool[] previousInteractable;

    private void Update()
    {
        if (settingPopup != null && settingPopup.activeSelf && Input.GetButtonDown("Cancel"))
            ClosePopup();
    }

    public void OpenPopup()
    {
        if (settingPopup == null || settingPopup.activeSelf || SceneTransition.IsLoading)
            return;

        if (titleControls != null)
        {
            previousInteractable = new bool[titleControls.Length];
            for (int i = 0; i < titleControls.Length; i++)
            {
                if (titleControls[i] == null)
                    continue;

                previousInteractable[i] = titleControls[i].interactable;
                titleControls[i].interactable = false;
            }
        }

        settingPopup.transform.SetAsLastSibling();
        settingPopup.SetActive(true);
        if (EventSystem.current != null && firstSelectedUI != null)
        {
            EventSystem.current.SetSelectedGameObject(firstSelectedUI);
        }
    }

    public void ClosePopup()
    {
        if (settingPopup == null || !settingPopup.activeSelf)
            return;

        settingPopup.SetActive(false);
        if (previousInteractable != null)
        {
            for (int i = 0; i < titleControls.Length; i++)
            {
                if (titleControls[i] != null)
                    titleControls[i].interactable = previousInteractable[i];
            }
            previousInteractable = null;
        }

        if (EventSystem.current != null && closedSelectedUI != null)
        {
            EventSystem.current.SetSelectedGameObject(closedSelectedUI);
        }
    }
}
