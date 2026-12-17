using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public class CircusWarpHat : MonoBehaviour
{
    // ========================================
    // ワープ設定
    // ========================================

    [Header("ワープ設定")]
    [SerializeField, Min(0f)]
    private float warpCooldown = 0.5f;

    [SerializeField, Min(0f)]
    private float exitOffset = 0.8f;

    // ========================================
    // ハット管理
    // ========================================

    private CircusWarpHat[] allHats;

    private float nextWarpTime;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Initialize(CircusWarpHat[] hats)
    {
        allHats = hats;
    }

    // ========================================
    // Ball接触判定
    // ========================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (allHats == null)
            return;

        if (Time.time < nextWarpTime)
            return;

        Rigidbody2D rb = other.attachedRigidbody;

        if (rb == null)
            return;

        // 本物のBallだけを対象にする
        Ball ball = rb.GetComponent<Ball>();

        if (ball == null)
            return;

        // ランダムなワープ先を取得
        CircusWarpHat targetHat = GetRandomHat();

        if (targetHat == null)
            return;

        WarpBall(rb, targetHat);
    }

    // ========================================
    // ランダムなワープ先を取得
    // ========================================

    private CircusWarpHat GetRandomHat()
    {
        List<CircusWarpHat> candidates =
            new List<CircusWarpHat>();

        foreach (CircusWarpHat hat in allHats)
        {
            // 自分自身と消滅したハットは除外
            if (hat == null ||
                hat == this ||
                !hat.isActiveAndEnabled)
            {
                continue;
            }

            candidates.Add(hat);
        }

        if (candidates.Count == 0)
            return null;

        int index = Random.Range(
            0,
            candidates.Count
        );

        return candidates[index];
    }

    // ========================================
    // ワープ処理
    // ========================================

    private void WarpBall(
        Rigidbody2D rb,
        CircusWarpHat targetHat
    )
    {
        // 現在の速度を保存
        Vector2 velocity = rb.linearVelocity;

        Vector2 direction = velocity.normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.right;
        }

        // ワープ先の座標
        Vector2 targetPosition =
            (Vector2)targetHat.transform.position;

        Vector2 exitPosition =
            targetPosition + direction * exitOffset;

        // 全ハットの再ワープを防止
        foreach (CircusWarpHat hat in allHats)
        {
            if (hat != null)
            {
                hat.nextWarpTime =
                    Time.time + warpCooldown;
            }
        }

        // Ballをワープ
        rb.position = exitPosition;

        // 速度と進行方向を維持
        rb.linearVelocity = velocity;

        Debug.Log(
            $"【Circus】{gameObject.name} から " +
            $"{targetHat.gameObject.name} にワープ！"
        );

        // ★追加：ワープ後に全ハットを消滅
        RemoveAllHats();
    }

    // ========================================
    // 全ハット消滅
    // ========================================

    private void RemoveAllHats()
    {
        if (allHats == null)
            return;

        foreach (CircusWarpHat hat in allHats)
        {
            if (hat != null)
            {
                // 当たり判定と表示を即座に無効化
                hat.gameObject.SetActive(false);

                Destroy(hat.gameObject);
            }
        }

        Debug.Log(
            "【Circus】全ワープハット消滅！"
        );
    }
}