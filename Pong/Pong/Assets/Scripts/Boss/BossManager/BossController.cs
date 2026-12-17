using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("第1形態データ")]
    public BossData data;

    [Header("第2形態設定")]
    [SerializeField]
    private BossData secondPhaseData;

    [SerializeField]
    private BossPhaseChangerBase phaseChanger;

    [Header("第3形態設定")]
    [SerializeField]
    private BossData thirdPhaseData;

    [SerializeField]
    private BossPhaseChangerBase thirdPhaseChanger;

    [Header("Sprite HPバー")]
    [SerializeField]
    private Transform hpFill;

    [Header("Bossギミック")]
    [SerializeField]
    private BallGimmickRunner gimmickRunner;

    [Header("ダメージ管理")]
    [SerializeField]
    private BossDamageManager damageManager;

    [Header("クリア表示")]
    [SerializeField]
    private GameObject clearText;

    [Header("効果音")]
    [SerializeField]
    private AudioClip hitSE;

    [SerializeField]
    private AudioClip deadSE;

    [Header("撃破演出")]
    [Min(0f)]
    [SerializeField]
    private float deadWaitTime = 0.8f;

    protected float hp;
    protected float moveSpeed;
    protected float moveRangeX;
    protected float moveRangeY;

    private BossData currentData;

    private bool battleStarted;
    private bool isDead;
    private bool phaseChanging;
    private MatchEndController matchEndController;

    // 現在の形態
    private int currentPhase = 1;

    private Vector3 hpFillStartScale;
    private Vector3 hpFillStartPosition;

    // ========================================
    // 状態取得
    // ========================================

    public float CurrentHP => hp;

    public float MaxHP =>
        currentData != null
            ? currentData.maxHP
            : 0f;

    public bool BattleStarted => battleStarted;

    public bool IsDead => isDead;

    public bool IsPhaseChanging => phaseChanging;

    public int CurrentPhase => currentPhase;

    public bool IsSecondPhase => currentPhase == 2;

    public bool IsThirdPhase => currentPhase == 3;

    // ========================================
    // 初期化
    // ========================================

    protected virtual void Start()
    {
        if (clearText != null)
        {
            clearText.SetActive(false);
        }

        if (data == null)
        {
            Debug.LogError(
                "第1形態のBossDataが設定されていません。",
                this
            );

            enabled = false;
            return;
        }

        if (hpFill != null)
        {
            hpFillStartScale =
                hpFill.localScale;

            hpFillStartPosition =
                hpFill.localPosition;
        }

        currentPhase = 1;
        currentData = data;

        ApplyBossData(currentData, true);

        FindPhaseChanger();

        UpdateHpBar();
        NotifyHpChanged();

        if (damageManager != null)
        {
            StartCoroutine(
                damageManager.StartInvincible(0f)
            );
        }
    }

    // ========================================
    // 更新
    // ========================================

    protected virtual void Update()
    {
        if (!battleStarted ||
            isDead ||
            phaseChanging)
        {
            return;
        }

        Move();
    }

    protected virtual void Move()
    {
    }

    // ========================================
    // 戦闘開始・停止
    // ========================================

    public void SetBattleStarted(bool started)
    {
        if (isDead)
        {
            return;
        }

        if (phaseChanging && started)
        {
            return;
        }

        battleStarted = started;

        Debug.Log(
            $"BattleStarted = {battleStarted}",
            this
        );
    }

    // ========================================
    // ダメージ処理
    // ========================================

    public virtual void TakeDamage(float damage)
    {
        if (!battleStarted ||
            isDead ||
            phaseChanging)
        {
            return;
        }

        if (damage <= 0f)
        {
            return;
        }

        if (damageManager != null &&
            damageManager.IsInvincible)
        {
            return;
        }

        hp -= damage;
        hp = Mathf.Max(hp, 0f);

        UpdateHpBar();
        NotifyHpChanged();

        if (hp <= 0f)
        {
            HandleHpZero();
            return;
        }

        if (damageManager != null)
        {
            damageManager.PlayHitEffect(this);
        }
    }

    // ========================================
    // HPが0になったとき
    // ========================================

    private void HandleHpZero()
    {
        if (isDead || phaseChanging)
        {
            return;
        }

        // 第1形態 → 第2形態
        if (currentPhase == 1 &&
            secondPhaseData != null &&
            phaseChanger != null)
        {
            StartPhase(
                2,
                secondPhaseData,
                phaseChanger
            );

            return;
        }

        // 第2形態 → 第3形態
        if (currentPhase == 2 &&
            thirdPhaseData != null &&
            thirdPhaseChanger != null)
        {
            StartPhase(
                3,
                thirdPhaseData,
                thirdPhaseChanger
            );

            return;
        }

        // 次の形態が存在しない場合は撃破
        Die();
    }

    // ========================================
    // 形態変化開始
    // ========================================

    private void StartPhase(
        int nextPhase,
        BossData nextData,
        BossPhaseChangerBase changer)
    {
        if (isDead || phaseChanging)
        {
            return;
        }

        phaseChanging = true;
        battleStarted = false;

        currentPhase = nextPhase;

        Debug.Log(
            $"第{nextPhase}形態への変化開始",
            this
        );

        changer.StartPhaseChange(
            () => CompletePhase(nextData)
        );
    }

    // ========================================
    // 形態変化完了
    // ========================================

    private void CompletePhase(BossData nextData)
    {
        if (isDead)
        {
            return;
        }

        if (nextData == null)
        {
            phaseChanging = false;
            Die();
            return;
        }

        currentData = nextData;

        // 新しい形態のHP・ステータスを適用
        ApplyBossData(currentData, true);

        UpdateHpBar();
        NotifyHpChanged();

        phaseChanging = false;
        battleStarted = true;

        // 形態変化直後の無敵時間
        if (damageManager != null)
        {
            StartCoroutine(
                damageManager.StartInvincible(1f)
            );
        }

        Debug.Log(
            $"第{currentPhase}形態開始：" +
            $"HP {hp} / {MaxHP}",
            this
        );
    }

    // ========================================
    // BossData適用
    // ========================================

    private void ApplyBossData(
        BossData bossData,
        bool recoverHp)
    {
        if (bossData == null)
        {
            return;
        }

        if (recoverHp)
        {
            hp = Mathf.Max(
                bossData.maxHP,
                0f
            );
        }

        moveSpeed = bossData.moveSpeed;
        moveRangeX = bossData.moveRangeX;
        moveRangeY = bossData.moveRangeY;
    }

    // ========================================
    // HPバー更新
    // ========================================

    private void UpdateHpBar()
    {
        if (hpFill == null)
        {
            return;
        }

        if (currentData == null ||
            currentData.maxHP <= 0f)
        {
            return;
        }

        float hpPercent = Mathf.Clamp01(
            hp / currentData.maxHP
        );

        hpFill.localScale =
            new Vector3(
                hpFillStartScale.x * hpPercent,
                hpFillStartScale.y,
                hpFillStartScale.z
            );

        hpFill.localPosition =
            new Vector3(
                hpFillStartPosition.x -
                hpFillStartScale.x *
                (1f - hpPercent) * 0.5f,
                hpFillStartPosition.y,
                hpFillStartPosition.z
            );
    }

    // ========================================
    // ギミックへのHP通知
    // ========================================

    private void NotifyHpChanged()
    {
        if (gimmickRunner == null ||
            currentData == null)
        {
            return;
        }

        gimmickRunner.OnBossHpChanged(
            hp,
            currentData.maxHP
        );
    }

    // ========================================
    // 形態変化スクリプト検索
    // ========================================

    private void FindPhaseChanger()
    {
        if (phaseChanger == null)
        {
            phaseChanger =
                GetComponent<BossPhaseChangerBase>();
        }

        if (phaseChanger == null)
        {
            phaseChanger =
                GetComponentInChildren
                    <BossPhaseChangerBase>(true);
        }

        if (phaseChanger == null)
        {
            phaseChanger =
                GetComponentInParent
                    <BossPhaseChangerBase>();
        }

        if (secondPhaseData != null &&
            phaseChanger == null)
        {
            Debug.LogWarning(
                "第2形態のPhaseChangerが未設定です。",
                this
            );
        }

        if (thirdPhaseData != null &&
            thirdPhaseChanger == null)
        {
            Debug.LogWarning(
                "第3形態のPhaseChangerが未設定です。",
                this
            );
        }
    }

    // ========================================
    // 撃破処理
    // ========================================

    internal void SetMatchEndController(MatchEndController controller)
    {
        matchEndController = controller;
    }

    protected virtual void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        battleStarted = false;
        phaseChanging = false;

        if (matchEndController != null)
        {
            matchEndController.ReportBossVictory(deadWaitTime);
            return;
        }

        StartCoroutine(DieCoroutine());
    }

    private IEnumerator DieCoroutine()
    {
        yield return new WaitForSecondsRealtime(
            deadWaitTime
        );

        ShowDefeatPresentation();
    }

    internal void ShowDefeatPresentation()
    {
        if (clearText != null)
        {
            clearText.SetActive(true);
        }

        Time.timeScale = 0f;

        gameObject.SetActive(false);
    }

    // ========================================
    // HP直接設定
    // ========================================

    protected void SetBossHP(float newHP)
    {
        if (isDead || currentData == null)
        {
            return;
        }

        hp = Mathf.Clamp(
            newHP,
            0f,
            currentData.maxHP
        );

        UpdateHpBar();
        NotifyHpChanged();

        if (hp <= 0f &&
            battleStarted &&
            !phaseChanging)
        {
            HandleHpZero();
        }
    }
}