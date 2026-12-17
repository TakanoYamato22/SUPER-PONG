using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class Paddle : MonoBehaviour
{
    protected Rigidbody2D paddleRb;

    [Header("通常移動")]
    public float speed = 5f;

    [Header("ボスギミック用スピード")]
    [SerializeField] private float bossSpeedMultiplier = 1.5f;

    private float normalSpeed;
    private bool bossSpeedUp;

    [Header("慣性")]
    [SerializeField] private bool inertiaEnabled;

    [Min(0f)]
    [SerializeField] private float acceleration = 18f;

    [Min(0f)]
    [SerializeField] private float deceleration = 7f;

    [Min(0f)]
    [SerializeField] private float turnAcceleration = 28f;

    [Header("水中ステージ")]
    [SerializeField] private bool underwaterEnabled;

    [SerializeField, Range(0f, 1f)]
    private float underwaterUpMultiplier = 0.6f;

    [Min(0f)]
    [SerializeField] private float underwaterSinkSpeed = 2f;

    [Header("Smash")]
    public float smashPower = 2f;

    private Vector3 originalScale;
    private Coroutine growCoroutine;
    private Coroutine speedCoroutine;

    private float inertiaVelocity;

    // 操作反転
    private bool reverseEnabled;
    private Coroutine reverseCoroutine;

    public bool IsReversed => reverseEnabled;

    // ========================================
    // 初期化
    // ========================================

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
        normalSpeed = speed;

        paddleRb = GetComponent<Rigidbody2D>();

        paddleRb.bodyType = RigidbodyType2D.Kinematic;
        paddleRb.gravityScale = 0f;

        paddleRb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;

        paddleRb.interpolation =
            RigidbodyInterpolation2D.Interpolate;

        paddleRb.constraints =
            RigidbodyConstraints2D.FreezeRotation;

        paddleRb.linearVelocity = Vector2.zero;
        paddleRb.angularVelocity = 0f;
    }

    // ========================================
    // 共通移動処理
    // ========================================

    protected void MovePaddle(float newY, float limitY)
    {
        newY = Mathf.Clamp(newY, -limitY, limitY);

        paddleRb.MovePosition(
            new Vector2(
                paddleRb.position.x,
                newY
            )
        );

        if (newY <= -limitY || newY >= limitY)
        {
            StopInertia();
        }
    }

    protected void StopPaddleMovement()
    {
        StopInertia();

        paddleRb.linearVelocity = Vector2.zero;
        paddleRb.angularVelocity = 0f;
    }

    // ========================================
    // 移動速度計算
    // ========================================

    protected float CalculateMoveVelocity(
        float moveInput,
        float deltaTime)
    {
        moveInput = Mathf.Clamp(moveInput, -1f, 1f);

        if (reverseEnabled)
        {
            moveInput *= -1f;
        }

        // 水中ステージ
        if (underwaterEnabled)
        {
            float velocity;

            if (moveInput > 0f)
            {
                velocity =
                    moveInput *
                    speed *
                    underwaterUpMultiplier;
            }
            else if (moveInput < 0f)
            {
                velocity = moveInput * speed;
            }
            else
            {
                velocity = -underwaterSinkSpeed;
            }

            inertiaVelocity = velocity;

            return velocity;
        }

        // 通常ステージ
        if (!inertiaEnabled)
        {
            inertiaVelocity = moveInput * speed;
            return inertiaVelocity;
        }

        float targetVelocity = moveInput * speed;

        if (Mathf.Abs(moveInput) < 0.01f)
        {
            inertiaVelocity = Mathf.MoveTowards(
                inertiaVelocity,
                0f,
                deceleration * deltaTime
            );

            return inertiaVelocity;
        }

        bool changingDirection =
            Mathf.Abs(inertiaVelocity) > 0.01f &&
            Mathf.Sign(inertiaVelocity) !=
            Mathf.Sign(targetVelocity);

        float currentAcceleration =
            changingDirection
                ? turnAcceleration
                : acceleration;

        inertiaVelocity = Mathf.MoveTowards(
            inertiaVelocity,
            targetVelocity,
            currentAcceleration * deltaTime
        );

        return inertiaVelocity;
    }

    // ========================================
    // サーカスステージ：操作反転
    // ========================================

    public void Reverse(float duration)
    {
        if (reverseCoroutine != null)
        {
            StopCoroutine(reverseCoroutine);
            reverseCoroutine = null;
        }

        if (duration <= 0f)
        {
            SetReverseEnabled(false);
            return;
        }

        SetReverseEnabled(true);

        reverseCoroutine = StartCoroutine(
            ReverseRoutine(duration)
        );
    }

    private IEnumerator ReverseRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);

        SetReverseEnabled(false);

        reverseCoroutine = null;
    }

    public void SetReverseEnabled(bool enabled)
    {
        reverseEnabled = enabled;

        StopInertia();

        Debug.Log(
            $"{gameObject.name}：操作反転" +
            (enabled ? "ON" : "OFF"),
            this
        );
    }

    public void StopReverse()
    {
        if (reverseCoroutine != null)
        {
            StopCoroutine(reverseCoroutine);
            reverseCoroutine = null;
        }

        SetReverseEnabled(false);
    }

    private void OnDisable()
    {
        if (reverseCoroutine != null)
        {
            StopCoroutine(reverseCoroutine);
        }

        reverseEnabled = false;
        reverseCoroutine = null;
        inertiaVelocity = 0f;

        if (paddleRb != null)
        {
            paddleRb.linearVelocity = Vector2.zero;
        }
    }

    // ========================================
    // 水中ギミック
    // ========================================

    public void SetUnderwaterEnabled(bool enabled)
    {
        underwaterEnabled = enabled;

        StopInertia();

        Debug.Log(
            $"{gameObject.name}：水中ギミック" +
            (enabled ? "ON" : "OFF"),
            this
        );
    }

    public bool IsUnderwaterEnabled()
    {
        return underwaterEnabled;
    }

    // ========================================
    // 慣性
    // ========================================

    public void EnableInertia()
    {
        inertiaEnabled = true;

        Debug.Log(
            $"{gameObject.name}：慣性ON",
            this
        );
    }

    public void DisableInertia()
    {
        inertiaEnabled = false;
        inertiaVelocity = 0f;

        Debug.Log(
            $"{gameObject.name}：慣性OFF",
            this
        );
    }

    public void SetInertiaEnabled(bool enabled)
    {
        if (enabled)
        {
            EnableInertia();
        }
        else
        {
            DisableInertia();
        }
    }

    public void StopInertia()
    {
        inertiaVelocity = 0f;
    }

    public bool IsInertiaEnabled()
    {
        return inertiaEnabled;
    }

    // ========================================
    // ボスギミック用高速化
    // ========================================

    public void EnableBossSpeedUp()
    {
        bossSpeedUp = true;

        DisableInertia();

        speed = normalSpeed * bossSpeedMultiplier;

        Debug.Log(
            $"{gameObject.name}：高速モードON",
            this
        );
    }

    public void DisableBossSpeedUp()
    {
        bossSpeedUp = false;

        speed = normalSpeed;

        EnableInertia();
    }

    public bool IsBossSpeedUp()
    {
        return bossSpeedUp;
    }

    // ========================================
    // 位置リセット
    // ========================================

    public void ResetPosition()
    {
        StopPaddleMovement();

        paddleRb.position = new Vector2(
            paddleRb.position.x,
            0f
        );
    }

    // ========================================
    // パドル縮小
    // ========================================

    public void Shrink(float duration)
    {
        PaddleSizeController size =
            GetComponent<PaddleSizeController>();

        if (size != null)
        {
            size.Shrink(duration);
        }
    }

    // ========================================
    // パドル拡大
    // ========================================

    public void Grow(float duration)
    {
        if (growCoroutine != null)
        {
            StopCoroutine(growCoroutine);
        }

        growCoroutine = StartCoroutine(
            GrowRoutine(duration)
        );
    }

    private IEnumerator GrowRoutine(float duration)
    {
        transform.localScale = new Vector3(
            originalScale.x,
            originalScale.y * 1.5f,
            originalScale.z
        );

        yield return new WaitForSeconds(duration);

        transform.localScale = originalScale;

        growCoroutine = null;
    }

    // ========================================
    // 一時的な速度上昇
    // ========================================

    public void SpeedUp(float duration)
    {
        if (speedCoroutine != null)
        {
            StopCoroutine(speedCoroutine);
        }

        speedCoroutine = StartCoroutine(
            SpeedUpRoutine(duration)
        );
    }

    private IEnumerator SpeedUpRoutine(float duration)
    {
        float originalSpeed = speed;

        speed = originalSpeed * 1.3f;

        yield return new WaitForSeconds(duration);

        speed = originalSpeed;

        speedCoroutine = null;
    }
}