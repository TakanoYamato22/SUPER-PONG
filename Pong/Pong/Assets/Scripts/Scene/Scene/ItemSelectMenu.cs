using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSelectMenu : MonoBehaviour
{
    [Header("Item Database")]
    [SerializeField] private ItemData[] items;

    [Header("Player1 UI")]
    [SerializeField] private Image p1Icon;
    [SerializeField] private TMP_Text p1NameText;
    [SerializeField] private TMP_Text p1ReadyText;
    [SerializeField] private Image p1Panel;

    [Header("Player2 UI")]
    [SerializeField] private GameObject p2PanelObject;
    [SerializeField] private Image p2Icon;
    [SerializeField] private TMP_Text p2NameText;
    [SerializeField] private TMP_Text p2ReadyText;
    [SerializeField] private Image p2Panel;

    [Header("List UI")]
    [SerializeField] private TMP_Text listText;

    [Header("Start Manager")]
    [SerializeField] private GameStartManager gameStartManager;

    [SerializeField] private TMP_Text mouseTargetText;

    private int p1Index;
    private int p2Index;
    private int mousePlayer = 1;

    private ItemData[] Options => (items) ?? System.Array.Empty<ItemData>();

    private void Start()
    {
        GameSettings.ResetItemSelections();
        p1Index = NextIndex(-1, 1);
        p2Index = p1Index;
        bool needsPlayer2 = GameSettings.NeedPlayer2Selection();
        GameSettings.player2Ready = !needsPlayer2;
        if (p2PanelObject != null)
            p2PanelObject.SetActive(needsPlayer2);

        ApplyItem(1);
        if (needsPlayer2)
            ApplyItem(2);

        if (p1Index < 0)
            Debug.LogError("No item choices are configured.", this);

        UpdateMouseTarget();
        UpdateReadyUI();
        UpdateListUI();
    }

    private void Update()
    {
        if (SceneTransition.IsLoading)
            return;

        if (!GameSettings.player1Ready)
        {
            if (Input.GetKeyDown(InputConfig.p1SelectLeft))
                ChangeP1(-1);
            if (Input.GetKeyDown(InputConfig.p1SelectRight))
                ChangeP1(1);
        }
        if (Input.GetKeyDown(InputConfig.p1Ready))
            ToggleP1Ready();

        if (!GameSettings.NeedPlayer2Selection() || SceneTransition.IsLoading)
            return;

        if (!GameSettings.player2Ready)
        {
            if (Input.GetKeyDown(InputConfig.p2SelectLeft))
                ChangeP2(-1);
            if (Input.GetKeyDown(InputConfig.p2SelectRight))
                ChangeP2(1);
        }
        if (Input.GetKeyDown(InputConfig.p2Ready))
            ToggleP2Ready();
    }

    public void FocusPlayer1()
    {
        mousePlayer = 1;
        UpdateMouseTarget();
    }

    public void FocusPlayer2()
    {
        if (!GameSettings.NeedPlayer2Selection())
            return;

        mousePlayer = 2;
        UpdateMouseTarget();
    }

    public void SelectItem(ItemData selection)
    {
        if (selection == null)
            return;

        SelectIndex(mousePlayer, System.Array.IndexOf(Options, selection));
    }

    private void ChangeP1(int direction)
    {
        SelectIndex(1, NextIndex(p1Index, direction));
    }

    private void ChangeP2(int direction)
    {
        SelectIndex(2, NextIndex(p2Index, direction));
    }

    private void SelectIndex(int player, int index)
    {
        if (SceneTransition.IsLoading || GetOption(index) == null)
            return;

        if (player == 1)
        {
            if (GameSettings.player1Ready)
                return;
            p1Index = index;
        }
        else
        {
            if (!GameSettings.NeedPlayer2Selection() || GameSettings.player2Ready)
                return;
            p2Index = index;
        }

        ApplyItem(player);
    }

    private ItemData GetOption(int index)
    {
        var options = Options;
        return index >= 0 && index < options.Length ? options[index] : null;
    }

    private int NextIndex(int index, int direction)
    {
        var options = Options;
        for (int i = 0; i < options.Length; i++)
        {
            index = (index + direction + options.Length) % options.Length;
            if (options[index] != null)
                return index;
        }
        return -1;
    }

    private void ApplyItem(int player)
    {
        int index = player == 1 ? p1Index : p2Index;
        var data = GetOption(index);
        GameSettings.SetItemSelection(player, index, data);

        Image icon = player == 1 ? p1Icon : p2Icon;
        TMP_Text nameText = player == 1 ? p1NameText : p2NameText;
        if (icon != null)
        {
            icon.sprite = data != null ? data.icon : null;
            icon.enabled = data != null;
        }
        if (nameText != null)
            nameText.text = data != null ? data.itemName : "";
    }

    public void ToggleP1Ready()
    {
        if (SceneTransition.IsLoading || GetOption(p1Index) == null)
            return;

        GameSettings.player1Ready = !GameSettings.player1Ready;
        UpdateReadyUI();
        CheckStart();
    }

    public void ToggleP2Ready()
    {
        if (SceneTransition.IsLoading || !GameSettings.NeedPlayer2Selection() || GetOption(p2Index) == null)
            return;

        GameSettings.player2Ready = !GameSettings.player2Ready;
        UpdateReadyUI();
        CheckStart();
    }

    private void UpdateMouseTarget()
    {
        if (mouseTargetText == null)
            return;

        mouseTargetText.gameObject.SetActive(GameSettings.NeedPlayer2Selection());
        mouseTargetText.text = $"Selecting for P{mousePlayer}  |  Click a player panel to switch";
    }

    private void UpdateReadyUI()
    {
        if (p1ReadyText != null)
            p1ReadyText.text = GameSettings.player1Ready ? "READY" : "NOT READY";
        if (p1Panel != null)
            p1Panel.color = GameSettings.player1Ready ? new Color(0.4f, 1f, 0.4f) : new Color(0.5f, 0.8f, 1f);

        if (!GameSettings.NeedPlayer2Selection())
            return;

        if (p2ReadyText != null)
            p2ReadyText.text = GameSettings.player2Ready ? "READY" : "NOT READY";
        if (p2Panel != null)
            p2Panel.color = GameSettings.player2Ready ? new Color(0.4f, 1f, 0.4f) : new Color(1f, 0.5f, 0.5f);
    }

    private void UpdateListUI()
    {
        if (listText == null)
            return;

        var text = new System.Text.StringBuilder();
        foreach (var option in Options)
        {
            if (option != null)
                text.AppendLine(option.itemName);
        }
        listText.text = text.ToString();
    }

    private void CheckStart()
    {
        if (GameSettings.player1Ready && GameSettings.player2Ready && gameStartManager != null)
            gameStartManager.StartGame();
    }
}
