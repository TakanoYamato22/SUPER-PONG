using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircusWarpHatSpawner : MonoBehaviour
{
    // ========================================
    // Prefab
    // ========================================

    [Header("ワープハットPrefab")]
    [SerializeField]
    private CircusWarpHat warpHatPrefab;

    [Header("ハットの出現数")]
    [SerializeField, Min(2)]
    private int hatCount = 4;

    // ========================================
    // 出現時間設定
    // ========================================

    [Header("出現時間設定")]
    [SerializeField, Min(0.1f)]
    private float spawnInterval = 20f;

    [SerializeField, Min(0.1f)]
    private float lifeTime = 15f;

    [SerializeField]
    private bool playOnStart = true;

    // ========================================
    // 出現範囲
    // ========================================

    [Header("出現範囲")]
    [SerializeField]
    private float minX = -5f;

    [SerializeField]
    private float maxX = 5f;

    [SerializeField]
    private float minY = -3f;

    [SerializeField]
    private float maxY = 3f;

    // ========================================
    // ハット同士の距離
    // ========================================

    [Header("ハット同士の最低距離")]
    [SerializeField, Min(0f)]
    private float minHatDistance = 2f;

    [SerializeField, Min(1)]
    private int maxSpawnAttempts = 100;

    // ========================================
    // 生成したハット
    // ========================================

    private CircusWarpHat[] hats;

    private Coroutine spawnCoroutine;

    // ========================================
    // 初期化
    // ========================================

    private void Start()
    {
        if (playOnStart)
        {
            StartSpawner();
        }
    }

    // ========================================
    // ギミック開始
    // ========================================

    public void StartSpawner()
    {
        if (spawnCoroutine != null)
            return;

        if (warpHatPrefab == null)
        {
            Debug.LogWarning(
                "WarpHatPrefabが未設定です！",
                this
            );

            return;
        }

        spawnCoroutine =
            StartCoroutine(SpawnRoutine());
    }

    // ========================================
    // ギミック停止
    // ========================================

    public void StopSpawner()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);

            spawnCoroutine = null;
        }

        RemoveHats();
    }

    // ========================================
    // 生成ループ
    // ========================================

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // 出現まで待機
            yield return new WaitForSeconds(
                spawnInterval
            );

            SpawnHats();

            // 出現時間
            yield return new WaitForSeconds(
                lifeTime
            );

            RemoveHats();
        }
    }

    // ========================================
    // ハット生成
    // ========================================

    private void SpawnHats()
    {
        RemoveHats();

        List<Vector2> positions =
            new List<Vector2>();

        int count = Mathf.Max(2, hatCount);

        // 全ハットの出現位置を決定
        for (int i = 0; i < count; i++)
        {
            bool foundPosition = false;

            for (int j = 0; j < maxSpawnAttempts; j++)
            {
                Vector2 position = GetRandomPosition();

                if (!IsValidPosition(position, positions))
                    continue;

                positions.Add(position);

                foundPosition = true;

                break;
            }

            // 必要な位置を確保できなかった場合
            if (!foundPosition)
            {
                Debug.LogWarning(
                    "全ハットの出現位置を確保できませんでした！",
                    this
                );

                return;
            }
        }

        // ハットを格納する配列
        hats = new CircusWarpHat[count];

        // ハット生成
        for (int i = 0; i < count; i++)
        {
            hats[i] = Instantiate(
                warpHatPrefab,
                positions[i],
                Quaternion.identity
            );

            hats[i].gameObject.name =
                $"CircusWarpHat_{i + 1}";
        }

        // 全ハットに同じ配列を渡す
        foreach (CircusWarpHat hat in hats)
        {
            hat.Initialize(hats);
        }

        Debug.Log(
            $"【Circus】ワープハットが{count}個出現！"
        );
    }

    // ========================================
    // 出現位置の確認
    // ========================================

    private bool IsValidPosition(
        Vector2 position,
        List<Vector2> positions
    )
    {
        foreach (Vector2 existingPosition in positions)
        {
            float distance = Vector2.Distance(
                position,
                existingPosition
            );

            if (distance < minHatDistance)
            {
                return false;
            }
        }

        return true;
    }

    // ========================================
    // ランダムな出現位置
    // ========================================

    private Vector2 GetRandomPosition()
    {
        float x = Random.Range(minX, maxX);

        float y = Random.Range(minY, maxY);

        return new Vector2(x, y);
    }

    // ========================================
    // ハット消滅
    // ========================================

    private void RemoveHats()
    {
        if (hats == null)
            return;

        foreach (CircusWarpHat hat in hats)
        {
            if (hat != null)
            {
                hat.gameObject.SetActive(false);

                Destroy(hat.gameObject);
            }
        }

        hats = null;
    }

    // ========================================
    // 出現範囲の可視化
    // ========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;

        Vector3 center = new Vector3(
            (minX + maxX) / 2f,
            (minY + maxY) / 2f,
            0f
        );

        Vector3 size = new Vector3(
            Mathf.Abs(maxX - minX),
            Mathf.Abs(maxY - minY),
            0.1f
        );

        Gizmos.DrawWireCube(center, size);
    }

    // ========================================
    // 無効化時
    // ========================================

    private void OnDisable()
    {
        StopSpawner();
    }
}