using System.Collections;
using UnityEngine;

public class MatchEndController : MonoBehaviour
{
    [SerializeField] private BossController boss;
    [SerializeField] private PlayerHealth player1Health;
    [SerializeField] private PlayerHealth opponentHealth;

    [Tooltip("対戦終了時に操作やギミックを止めるためのコンポーネント。終了表示を担当するコンポーネントは含めない。")]
    [SerializeField] private MonoBehaviour[] gameplayToStop = new MonoBehaviour[0];

    [SerializeField, Min(0f)] private float clearDisplaySeconds = 1f;
    [SerializeField, Min(0f)] private float gameOverDisplaySeconds = 1f;

    private MatchResult acceptedResult;

    private void Awake()
    {
        if (boss != null)
            boss.SetMatchEndController(this);
        if (player1Health != null)
            player1Health.SetMatchEndController(this);
        if (opponentHealth != null)
            opponentHealth.SetMatchEndController(this);
    }

    private void LateUpdate()
    {
        // 演出側が途中で時間を戻しても、対戦はシーンが切り替わるまで停止する。
        if (acceptedResult != null)
            Time.timeScale = 0f;
    }

    internal bool TryFinishFromPlayerHealth(PlayerHealth health, MatchEndReason reason)
    {
        bool isPlayer1 = health == player1Health;
        bool isTwoPlayer = GameSettings.NeedPlayer2Selection();
        if (GameSettings.IsBoss())
        {
            if (!isPlayer1 && !isTwoPlayer)
                return false;

            return TryReportResult(MatchOutcome.Defeat, MatchParticipant.Boss,
                isPlayer1 ? MatchParticipant.Player1 : MatchParticipant.Player2, reason);
        }

        MatchParticipant opponent = isTwoPlayer ? MatchParticipant.Player2 : MatchParticipant.Cpu;
        MatchParticipant winner = isPlayer1 ? opponent : MatchParticipant.Player1;
        MatchParticipant loser = isPlayer1 ? MatchParticipant.Player1 : opponent;
        MatchOutcome outcome = winner == MatchParticipant.Cpu ? MatchOutcome.Defeat : MatchOutcome.Victory;
        return TryReportResult(outcome, winner, loser, reason);
    }

    internal void ReportBossVictory(float defeatWaitSeconds)
    {
        MatchParticipant winner = GameSettings.NeedPlayer2Selection()
            ? MatchParticipant.PlayerTeam : MatchParticipant.Player1;
        if (TryAcceptResult(MatchOutcome.Victory, winner, MatchParticipant.Boss, MatchEndReason.BossHpDepleted))
            StartCoroutine(ShowBossDefeatAndLoadResult(defeatWaitSeconds));
    }

    private IEnumerator ShowBossDefeatAndLoadResult(float defeatWaitSeconds)
    {
        yield return new WaitForSecondsRealtime(defeatWaitSeconds);
        if (boss != null)
            boss.ShowDefeatPresentation();

        yield return LoadResultAfter(clearDisplaySeconds);
    }

    public bool TryReportResult(MatchOutcome outcome, MatchParticipant winner,
        MatchParticipant loser, MatchEndReason reason)
    {
        if (!TryAcceptResult(outcome, winner, loser, reason))
            return false;

        float delay = outcome == MatchOutcome.Victory ? clearDisplaySeconds : gameOverDisplaySeconds;
        StartCoroutine(LoadResultAfter(delay));
        return true;
    }

    private bool TryAcceptResult(MatchOutcome outcome, MatchParticipant winner,
        MatchParticipant loser, MatchEndReason reason)
    {
        // 暫定仕様として、最初に受理した結果を採用する。
        if (acceptedResult != null)
            return false;

        acceptedResult = new MatchResult(GameSettings.gameMode, GameSettings.SelectedStage,
            outcome, winner, loser, reason);
        GameSettings.SetMatchResult(acceptedResult);

        foreach (MonoBehaviour behaviour in gameplayToStop)
        {
            if (behaviour == null || behaviour == this || behaviour == boss ||
                behaviour == player1Health || behaviour == opponentHealth)
                continue;

            behaviour.enabled = false;
            behaviour.StopAllCoroutines();
        }

        Time.timeScale = 0f;
        return true;
    }

    private IEnumerator LoadResultAfter(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        SceneTransition.TryLoad("Assets/Scenes/ResultScene.unity", this);
    }
}
