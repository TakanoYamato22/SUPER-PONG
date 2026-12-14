public static class GameSettings
{
    // プレイヤー人数
    // 1 = 1人
    // 2 = 2人
    private const int DefaultPlayerCount = 1;
    private const GameMode DefaultGameMode = GameMode.VS;
    private const string DefaultWinnerText = "Player Wins!";

    public static int playerCount = DefaultPlayerCount;

    // ゲームモード
    // VS   = 通常Pong
    // BOSS = ボス戦
    public static GameMode gameMode = DefaultGameMode;

    // ステージ番号
    public static int stageIndex = 0;
    public static StageData SelectedStage { get; private set; }

    // キャラクター選択
    public static int player1CharacterIndex = 0;
    public static int player2CharacterIndex = 0;

    // アイテム選択
    public static int player1ItemIndex = -1;
    public static int player2ItemIndex = -1;

    // Keep the legacy indices for callers that still select by number.
    private static (int Index, CharacterData Data) player1Character;
    private static (int Index, CharacterData Data) player2Character;
    private static (int Index, ItemData Data) player1Item;
    private static (int Index, ItemData Data) player2Item;
     
    // READY状態     
    public static bool player1Ready = false;
    public static bool player2Ready = false;

    // リザルト
    public static string winnerText = DefaultWinnerText;
    public static MatchResult LastMatchResult { get; private set; }

    // 2P選択が必要か
    // VSで2Pを選んだ時だけ2P選択が必要
    // Bossも2Pプレイなら2P選択が必要
    public static bool NeedPlayer2Selection()
    {
        return playerCount == 2;
    }

    // VSでCPU相手か
    public static bool IsVSCPU()
    {
        return gameMode == GameMode.VS && playerCount == 1;
    }

    // VSで2P対戦か

    public static bool IsVS2P()
    {
        return gameMode == GameMode.VS && playerCount == 2;
    }

    // ボス戦か
    public static bool IsBoss()
    {
        return gameMode == GameMode.BOSS;
    }

    public static void SetSelectedStage(StageData stage, int stageNumber)
    {
        SelectedStage = stage;
        stageIndex = stageNumber;
    }

    public static void ClearStageSelection()
    {
        SetSelectedStage(null, 0);
    }

    internal static void SetMatchResult(MatchResult result)
    {
        LastMatchResult = result;
        winnerText = result.GetDisplayText();
    }

    public static void ResetMatchState()
    {
        LastMatchResult = null;
        winnerText = DefaultWinnerText;
        player1Ready = false;
        player2Ready = false;
    }

    public static void ResetMatchSelections()
    {
        ClearStageSelection();
        ResetCharacterSelections();
        ResetItemSelections();
        ResetMatchState();
    }

    public static void ResetSession()
    {
        playerCount = DefaultPlayerCount;
        gameMode = DefaultGameMode;
        ResetMatchSelections();
    }

    internal static void SetCharacterSelection(int player, int index, CharacterData data)
    {
        if (player == 1)
        {
            player1CharacterIndex = index;
            player1Character = (index, data);
        }
        else
        {
            player2CharacterIndex = index;
            player2Character = (index, data);
        }
    }

    internal static CharacterData GetCharacterSelection(int player)
    {
        var selection = player == 1 ? player1Character : player2Character;
        int index = player == 1 ? player1CharacterIndex : player2CharacterIndex;
        return selection.Index == index ? selection.Data : null;
    }

    internal static void SetItemSelection(int player, int index, ItemData data)
    {
        if (player == 1)
        {
            player1ItemIndex = index;
            player1Item = (index, data);
        }
        else
        {
            player2ItemIndex = index;
            player2Item = (index, data);
        }
    }

    internal static ItemData GetItemSelection(int player)
    {
        var selection = player == 1 ? player1Item : player2Item;
        int index = player == 1 ? player1ItemIndex : player2ItemIndex;
        return selection.Index == index ? selection.Data : null;
    }

    public static void ResetCharacterSelections()
    {
        SetCharacterSelection(1, 0, null);
        SetCharacterSelection(2, 0, null);

        player1Ready = false;
        player2Ready = false;
    }

    public static void ResetItemSelections()
    {
        SetItemSelection(1, -1, null);
        SetItemSelection(2, -1, null);

        player1Ready = false;
        player2Ready = false;
    }
}
