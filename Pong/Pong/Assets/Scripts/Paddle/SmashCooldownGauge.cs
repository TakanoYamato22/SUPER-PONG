using UnityEngine;

public class SmashCooldownGauge : MonoBehaviour
{
    [Header("スマッシュ管理")]
    [SerializeField]
    private SmashController smashController;

    [Header("ゲージオブジェクト")]
    [SerializeField]
    private GameObject yellow;

    [SerializeField]
    private GameObject blue;

    [SerializeField]
    private GameObject black;

    [Header("スマッシュ封印時の色")]
    [SerializeField]
    private Color lockedColor = Color.red;

    private SpriteRenderer blueRenderer;

    private Vector3 originalScale;
    private Vector3 originalPosition;

    private Color originalBlueColor;
    private float spriteHeight = 1f;

    // ========================================
    // 初期化
    // ========================================

    private void Awake()
    {
        if (smashController == null)
        {
            smashController =
                GetComponentInParent<SmashController>();
        }

        if (smashController == null ||
            yellow == null ||
            blue == null ||
            black == null)
        {
            Debug.LogWarning(
                "クールタイムゲージの設定が不足しています。",
                this
            );

            enabled = false;
            return;
        }

        // Blueの初期状態を保存
        originalScale = blue.transform.localScale;
        originalPosition = blue.transform.localPosition;

        blueRenderer = blue.GetComponent<SpriteRenderer>();

        if (blueRenderer != null)
        {
            originalBlueColor = blueRenderer.color;

            if (blueRenderer.sprite != null)
            {
                spriteHeight =
                    blueRenderer.sprite.bounds.size.y;
            }
        }

        // 初期状態
        black.SetActive(true);

        UpdateGauge();
    }

    // ========================================
    // 更新
    // ========================================

    private void LateUpdate()
    {
        UpdateGauge();
    }

    // ========================================
    // ゲージ更新
    // ========================================

    private void UpdateGauge()
    {
        float cooldownTime =
            smashController.CooldownTime;

        float cooldownTimer =
            smashController.CooldownTimer;

        float ratio = cooldownTime > 0f
            ? 1f - cooldownTimer / cooldownTime
            : 1f;

        ratio = Mathf.Clamp01(ratio);

        // ========================================
        // スマッシュ封印中
        // ========================================

        if (smashController.IsSmashLocked)
        {
            yellow.SetActive(false);
            blue.SetActive(true);

            SetGaugeRatio(1f);

            if (blueRenderer != null)
            {
                blueRenderer.color = lockedColor;
            }

            return;
        }

        // ========================================
        // スマッシュ使用可能
        // ========================================

        if (cooldownTimer <= 0f)
        {
            yellow.SetActive(true);
            blue.SetActive(false);

            return;
        }

        // ========================================
        // クールタイム中
        // ========================================

        yellow.SetActive(false);
        blue.SetActive(true);

        if (blueRenderer != null)
        {
            blueRenderer.color = originalBlueColor;
        }

        SetGaugeRatio(ratio);
    }

    // ========================================
    // ゲージの伸縮
    // ========================================

    private void SetGaugeRatio(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);

        // 高さを変更
        blue.transform.localScale = new Vector3(
            originalScale.x,
            originalScale.y * ratio,
            originalScale.z
        );

        // 下から上に伸びるように位置を調整
        float offset =
            spriteHeight *
            originalScale.y *
            (1f - ratio) * 0.5f;

        blue.transform.localPosition = new Vector3(
            originalPosition.x,
            originalPosition.y - offset,
            originalPosition.z
        );
    }
}