using UnityEngine;

public class PlayerPaddle : Paddle
{
    [SerializeField]
    private SmashController smashController;

    public float limitY = 3.5f;

    private float moveInput;

    // ========================================
    // 入力処理
    // ========================================

    private void Update()
    {
        if (smashController != null &&
            smashController.IsCharging)
        {
            moveInput = 0f;
            return;
        }

        if (Input.GetKey(KeyCode.W))
        {
            moveInput = 1f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            moveInput = -1f;
        }
        else
        {
            moveInput = 0f;
        }
    }

    // ========================================
    // 移動処理
    // ========================================

    private void FixedUpdate()
    {
        // スマッシュ中は完全停止
        if (smashController != null &&
            smashController.IsCharging)
        {
            StopPaddleMovement();
            return;
        }

        float velocity = CalculateMoveVelocity(
            moveInput,
            Time.fixedDeltaTime
        );

        float newY =
            paddleRb.position.y +
            velocity * Time.fixedDeltaTime;

        MovePaddle(newY, limitY);
    }
}