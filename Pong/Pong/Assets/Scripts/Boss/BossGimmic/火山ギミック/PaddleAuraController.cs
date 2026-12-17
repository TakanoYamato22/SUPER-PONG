using UnityEngine;

[RequireComponent(typeof(Paddle))]
public class PaddleAuraController : MonoBehaviour
{
    [Header("火山ステージ")]
    [SerializeField]
    private VolcanoBossController bossController;

    [SerializeField]
    private VolcanoPhaseChanger phaseChanger;

    [Header("エフェクト")]
    [SerializeField]
    private GameObject flameAura;

    [SerializeField]
    private GameObject iceAura;

    private Paddle paddle;

    // ========================================
    // 初期化
    // ========================================

    private void Awake()
    {
        paddle = GetComponent<Paddle>();

        SetAura(false, false);
    }

    // ========================================
    // エフェクト更新
    // ========================================

    private void LateUpdate()
    {
        // 参照がない場合
        if (bossController == null ||
            phaseChanger == null ||
            paddle == null)
        {
            SetAura(false, false);
            return;
        }

        // ボス撃破後・戦闘終了時
        if (bossController.IsDead ||
            !bossController.BattleStarted)
        {
            SetAura(false, false);
            return;
        }

        // 第1形態・形態変化中
        if (!phaseChanger.isActiveAndEnabled ||
            !phaseChanger.PhaseChanged ||
            phaseChanger.PhaseChanging ||
            !bossController.IsSecondPhase)
        {
            SetAura(false, false);
            return;
        }

        // ====================================
        // 高速モード：炎
        // ====================================

        if (paddle.IsBossSpeedUp())
        {
            SetAura(true, false);
            return;
        }

        // ====================================
        // 慣性モード：氷
        // ====================================

        if (paddle.IsInertiaEnabled())
        {
            SetAura(false, true);
            return;
        }

        // 通常状態
        SetAura(false, false);
    }

    // ========================================
    // エフェクト切り替え
    // ========================================

    private void SetAura(bool flame, bool ice)
    {
        if (flameAura != null &&
            flameAura.activeSelf != flame)
        {
            flameAura.SetActive(flame);
        }

        if (iceAura != null &&
            iceAura.activeSelf != ice)
        {
            iceAura.SetActive(ice);
        }
    }

    // ========================================
    // 無効化時
    // ========================================

    private void OnDisable()
    {
        SetAura(false, false);
    }
}