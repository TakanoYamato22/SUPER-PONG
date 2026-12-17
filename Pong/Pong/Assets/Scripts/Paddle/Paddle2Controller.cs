using UnityEngine;

public class Player2Paddle : Paddle
{
    [Header("Player2 Key")]
    [SerializeField]
    private KeyCode upKey = KeyCode.UpArrow;

    [SerializeField]
    private KeyCode downKey = KeyCode.DownArrow;

    [SerializeField]
    private SmashController smashController;

    public float limitY = 3.5f;

    private float moveInput;

    // ========================================
    // ì¸óÕèàóù
    // ========================================

    private void Update()
    {
        if (smashController != null &&
            smashController.IsCharging)
        {
            moveInput = 0f;
            return;
        }

        if (Input.GetKey(upKey))
        {
            moveInput = 1f;
        }
        else if (Input.GetKey(downKey))
        {
            moveInput = -1f;
        }
        else
        {
            moveInput = 0f;
        }
    }

    // ========================================
    // à⁄ìÆèàóù
    // ========================================

    private void FixedUpdate()
    {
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