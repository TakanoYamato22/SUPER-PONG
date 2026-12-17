using System;
using System.Collections;
using UnityEngine;

public class CircusThirdPhaseChanger : BossPhaseChangerBase
{
    [Header("暗転")]
    [SerializeField]
    private ScreenFader screenFader;

    [Header("ボスの見た目")]
    [SerializeField]
    private GameObject secondBossVisual;

    [SerializeField]
    private GameObject thirdBossVisual;

    [Header("背景")]
    [SerializeField]
    private GameObject secondBackground;

    [SerializeField]
    private GameObject thirdBackground;

    [Header("第3形態変化エフェクト")]
    [SerializeField]
    private ParticleSystem phaseChangeEffect;

    [Header("進化前の演出時間")]
    [SerializeField, Min(0f)]
    private float effectDuration = 2f;

    [Header("暗転時間")]
    [SerializeField, Min(0f)]
    private float blackScreenDuration = 0.3f;

    private bool phaseChanged;
    private bool phaseChanging;
    private Coroutine phaseCoroutine;

    private float previousTimeScale = 1f;

    public override bool PhaseChanged => phaseChanged;
    public override bool PhaseChanging => phaseChanging;

    // ========================================
    // 初期化
    // ========================================

    private void Awake()
    {
        // 第2形態の表示状態は変更しない

        if (thirdBossVisual != null)
        {
            thirdBossVisual.SetActive(false);
        }

        if (thirdBackground != null)
        {
            thirdBackground.SetActive(false);
        }

        StopPhaseChangeEffect();
    }

    // ========================================
    // 第3形態変化開始
    // ========================================

    public override void StartPhaseChange(
        Action onFinished = null)
    {
        if (phaseChanged || phaseChanging)
        {
            return;
        }

        phaseCoroutine = StartCoroutine(
            PhaseChangeRoutine(onFinished)
        );
    }

    // ========================================
    // 第3形態変化演出
    // ========================================

    private IEnumerator PhaseChangeRoutine(
        Action onFinished)
    {
        phaseChanging = true;

        previousTimeScale = Time.timeScale;

        // 戦闘停止
        Time.timeScale = 0f;

        Debug.Log("Circus：第3形態への変身開始！");

        // ========================================
        // 1. 変身前のエフェクト
        // ========================================

        PlayPhaseChangeEffect();

        yield return new WaitForSecondsRealtime(
            effectDuration
        );

        // ========================================
        // 2. 暗転
        // ========================================

        if (screenFader != null)
        {
            yield return StartCoroutine(
                screenFader.FadeToBlack()
            );
        }

        StopPhaseChangeEffect();

        // ========================================
        // 3. ボスの見た目を切り替え
        // ========================================

        if (thirdBossVisual != null)
        {
            thirdBossVisual.SetActive(true);

            if (secondBossVisual != null &&
                secondBossVisual != thirdBossVisual &&
                !WouldDisableThisComponent(secondBossVisual))
            {
                secondBossVisual.SetActive(false);
            }
        }

        // ========================================
        // 4. 背景を切り替え
        // ========================================

        if (thirdBackground != null)
        {
            thirdBackground.SetActive(true);

            if (secondBackground != null &&
                secondBackground != thirdBackground &&
                !WouldDisableThisComponent(secondBackground))
            {
                secondBackground.SetActive(false);
            }
        }

        // ========================================
        // 5. 暗転状態を維持
        // ========================================

        yield return new WaitForSecondsRealtime(
            blackScreenDuration
        );

        // ========================================
        // 6. 明転
        // ========================================

        if (screenFader != null)
        {
            yield return StartCoroutine(
                screenFader.FadeFromBlack()
            );
        }

        // ========================================
        // 7. 戦闘再開
        // ========================================

        Time.timeScale = previousTimeScale;

        phaseChanged = true;
        phaseChanging = false;
        phaseCoroutine = null;

        // BossController側で第3形態のHPを適用
        onFinished?.Invoke();

        Debug.Log("Circus：第3形態開始！");
    }

    // ========================================
    // 変身エフェクト再生
    // ========================================

    private void PlayPhaseChangeEffect()
    {
        if (phaseChangeEffect == null)
        {
            return;
        }

        GameObject effectObject =
            phaseChangeEffect.gameObject;

        if (!effectObject.activeSelf)
        {
            effectObject.SetActive(true);
        }

        if (!effectObject.activeInHierarchy)
        {
            Debug.LogWarning(
                "変身エフェクトの親が無効です！",
                effectObject
            );

            return;
        }

        var main = phaseChangeEffect.main;

        // TimeScaleが0でもParticleを再生
        main.useUnscaledTime = true;

        phaseChangeEffect.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        phaseChangeEffect.Play(true);
    }

    // ========================================
    // 変身エフェクト停止
    // ========================================

    private void StopPhaseChangeEffect()
    {
        if (phaseChangeEffect == null)
        {
            return;
        }

        phaseChangeEffect.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    // ========================================
    // 自分自身の無効化を防止
    // ========================================

    private bool WouldDisableThisComponent(
        GameObject target)
    {
        if (target == null)
        {
            return false;
        }

        return target == gameObject ||
               transform.IsChildOf(target.transform);
    }

    // ========================================
    // 無効化されたとき
    // ========================================

    private void OnDisable()
    {
        if (phaseChanging)
        {
            Time.timeScale = previousTimeScale;
        }

        if (phaseCoroutine != null)
        {
            StopCoroutine(phaseCoroutine);
            phaseCoroutine = null;
        }

        StopPhaseChangeEffect();

        phaseChanging = false;
    }
}