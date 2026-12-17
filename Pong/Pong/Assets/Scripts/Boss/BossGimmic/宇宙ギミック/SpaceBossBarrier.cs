using System.Collections;
using UnityEngine;

public class SpaceBossBarrier : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private SpaceBossController boss;
    [SerializeField] private GameObject barrierVisual;
    [SerializeField] private Collider2D barrierCollider;

    [Header("バリア設定")]
    [SerializeField, Range(0f, 1f)]
    private float activateHpRatio = 0.3f;

    [SerializeField] private float respawnTime = 10f;

    [Header("バリア破壊エフェクト")]
    [SerializeField] private GameObject breakEffectPrefab;

    [SerializeField] private float breakEffectDuration = 2f;

    [SerializeField] private float breakEffectScale = 1f;

    private bool unlocked;
    private bool barrierActive;
    private Coroutine respawnCoroutine;

    public bool IsBarrierActive => barrierActive;

    // ========================================
    // 初期化
    // ========================================

    private void Start()
    {
        if (boss == null)
            boss = GetComponentInParent<SpaceBossController>();

        if (barrierCollider == null)
            barrierCollider = GetComponent<Collider2D>();

        SetBarrierActive(false);
    }

    // ========================================
    // バリア展開判定
    // ========================================

    private void Update()
    {
        if (boss == null || boss.IsDead)
            return;

        if (!unlocked &&
            boss.BattleStarted &&
            boss.MaxHP > 0f &&
            boss.CurrentHP / boss.MaxHP <= activateHpRatio)
        {
            unlocked = true;

            SetBarrierActive(true);
        }
    }

    // ========================================
    // バリア破壊
    // ========================================

    public void BreakBarrier()
    {
        if (!barrierActive)
            return;

        // 破壊エフェクト再生
        PlayBreakEffect();

        // バリアを消す
        SetBarrierActive(false);

        Debug.Log("宇宙ボスのバリア破壊！");

        if (respawnCoroutine != null)
            StopCoroutine(respawnCoroutine);

        respawnCoroutine =
            StartCoroutine(RespawnBarrier());
    }

    // ========================================
    // 破壊エフェクト
    // ========================================

    private void PlayBreakEffect()
    {
        if (breakEffectPrefab == null)
        {
            Debug.LogWarning(
                "バリア破壊エフェクトが設定されていません！"
            );

            return;
        }

        Vector3 effectPosition = transform.position;
        Vector3 effectScale = Vector3.one;

        // シールドの位置・大きさを取得
        if (barrierVisual != null)
        {
            effectPosition =
                barrierVisual.transform.position;

            effectScale =
                barrierVisual.transform.lossyScale;
        }

        // Bossの子にせず、独立して生成
        GameObject effect = Instantiate(
            breakEffectPrefab,
            effectPosition,
            Quaternion.identity
        );

        effect.transform.localScale =
            effectScale * breakEffectScale;

        // Particle Systemを再生
        ParticleSystem[] particles =
            effect.GetComponentsInChildren<ParticleSystem>(
                true
            );

        foreach (ParticleSystem ps in particles)
        {
            ps.Stop(
                false,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            ps.Play(false);
        }

        // 再生終了後に削除
        Destroy(effect, breakEffectDuration);
    }

    // ========================================
    // バリア復活
    // ========================================

    private IEnumerator RespawnBarrier()
    {
        yield return new WaitForSeconds(respawnTime);

        if (boss != null && !boss.IsDead)
        {
            SetBarrierActive(true);

            Debug.Log("宇宙ボスのバリア復活！");
        }

        respawnCoroutine = null;
    }

    // ========================================
    // バリアON・OFF
    // ========================================

    private void SetBarrierActive(bool active)
    {
        barrierActive = active;

        if (barrierVisual != null)
            barrierVisual.SetActive(active);

        if (barrierCollider != null)
            barrierCollider.enabled = active;
    }

    // ========================================
    // Ballとの当たり判定
    // ========================================

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!barrierActive)
            return;

        BallSmashManager smash =
            collision.GetComponentInParent<BallSmashManager>();

        if (smash == null)
            return;

        // スマッシュなら破壊
        if (smash.IsSmashed)
        {
            BreakBarrier();

            Debug.Log("スマッシュBallがバリアを貫通！");
        }
        else
        {
            // 通常Ballは反射
            Rigidbody2D rb =
                collision.attachedRigidbody;

            if (rb == null)
                return;

            Vector2 normal =
                ((Vector2)rb.position -
                 (Vector2)transform.position).normalized;

            if (normal == Vector2.zero)
                normal = -rb.linearVelocity.normalized;

            Vector2 velocity = rb.linearVelocity;

            // バリアに向かっているときだけ反射
            if (Vector2.Dot(velocity, normal) < 0f)
            {
                rb.linearVelocity =
                    Vector2.Reflect(velocity, normal);

                Debug.Log("通常Ballをバリアで反射！");
            }
        }
    }

    // ========================================
    // 無効化時
    // ========================================

    private void OnDisable()
    {
        if (respawnCoroutine != null)
        {
            StopCoroutine(respawnCoroutine);

            respawnCoroutine = null;
        }
    }
}