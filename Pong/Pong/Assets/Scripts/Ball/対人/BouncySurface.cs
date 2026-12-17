using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BouncySurface : MonoBehaviour
{
    public enum ForceType
    {
        Additive,
        Multiplicative
    }

    [Header("通常反射")]
    public ForceType forceType = ForceType.Additive;
    public float bounceStrength = 0f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem hitEffect;
    [SerializeField] private ParticleSystem smashEffect;

    [Header("Smash Impact")]
    [SerializeField] private float smashHitStopDuration = 0.035f;
    [SerializeField] private float smashShakeDuration = 0.14f;
    [SerializeField] private float smashShakeMagnitude = 0.14f;
    [SerializeField] private Color smashImpactColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private Color smashReturnImpactColor = new Color(1f, 0.25f, 0.35f, 1f);

    private SmashController smashController;
    private CharacterRuntimeStats characterStats;
    private Coroutine hitStopCoroutine;
    private Coroutine shakeCoroutine;
    private bool hitStopActive;
    private float savedTimeScale = 1f;
    private Vector3 appliedShakeOffset;
    private Transform shakenCameraTransform;

    private static Material smashSparkMaterial;

    private void Awake()
    {
        smashController = GetComponent<SmashController>();

        characterStats =
            GetComponent<CharacterRuntimeStats>();
    }

    private void OnCollisionEnter2D(
        Collision2D collision
    )
    {
        if (
            !collision.gameObject.TryGetComponent(
                out Ball ball
            )
        )
        {
            return;
        }

        BallSmashManager smashManager =
            ball.GetComponent<BallSmashManager>();

        Vector3 hitPoint =
            collision.contacts.Length > 0
            ? collision.contacts[0].point
            : transform.position;

        // ==============================================
        // スマッシュ成功
        // ==============================================

        if (
            smashController != null &&
            smashController.CanSmashNow()
        )
        {
            bool isSmashReturn =
                smashManager != null &&
                smashManager.IsSmashed;

            if (isSmashReturn)
            {
                smashManager.SmashReturn();
            }
            else if (smashManager != null)
            {
                smashManager.ApplySmash();
            }

            ApplyCharacterSmashMultiplier(ball);

            smashController.SuccessSmash();

            PlayEffect(
                smashEffect,
                hitPoint
            );

            PlayCoolSmashImpact(hitPoint, ball, isSmashReturn);

            return;
        }

        // ==============================================
        // 相手のスマッシュを通常反射
        // ==============================================

        if (
            smashManager != null &&
            smashManager.IsSmashed
        )
        {
            smashManager.EndSmash();

            PlayEffect(
                hitEffect,
                hitPoint
            );

            return;
        }

        // ==============================================
        // 通常反射
        // ==============================================

        switch (forceType)
        {
            case ForceType.Additive:

                ball.IncreaseSpeed(
                    bounceStrength
                );

                break;

            case ForceType.Multiplicative:

                float multiplier =
                    bounceStrength;

                float addAmount =
                    ball.currentSpeed *
                    (multiplier - 1f);

                ball.IncreaseSpeed(
                    addAmount
                );

                break;
        }

        PlayEffect(
            hitEffect,
            hitPoint
        );
    }

    private void ApplyCharacterSmashMultiplier(
        Ball ball
    )
    {
        if (
            ball == null ||
            characterStats == null
        )
        {
            return;
        }

        float multiplier =
            characterStats
                .FinalSmashSpeedMultiplier;

        bool allowBelowBaseSpeed =
            multiplier < 1f;

        ball.ApplyCharacterSpeedMultiplier(
            multiplier,
            allowBelowBaseSpeed
        );

        Debug.Log(
            gameObject.name +
            " Smash倍率: " +
            multiplier
        );
    }

    private void PlayEffect(
        ParticleSystem effect,
        Vector3 position
    )
    {
        if (effect == null)
            return;

        effect.transform.position = position;

        if (effect.isPlaying)
        {
            effect.Stop(
                true,
                ParticleSystemStopBehavior
                    .StopEmittingAndClear
            );
        }

        effect.Play();
    }

    private void PlayCoolSmashImpact(
        Vector3 hitPoint,
        Ball ball,
        bool isSmashReturn
    )
    {
        Color impactColor = isSmashReturn
            ? smashReturnImpactColor
            : smashImpactColor;

        Vector2 direction = Vector2.right;
        Rigidbody2D ballRb = ball != null ? ball.GetComponent<Rigidbody2D>() : null;
        if (ballRb != null && ballRb.linearVelocity.sqrMagnitude > 0.01f)
        {
            direction = ballRb.linearVelocity.normalized;
        }
        else if (transform.position.x > 0f)
        {
            direction = Vector2.left;
        }

        SpawnDirectionalSmashBurst(hitPoint, direction, impactColor, isSmashReturn);

        if (smashHitStopDuration > 0f && Time.timeScale > 0.1f)
        {
            if (hitStopCoroutine != null)
            {
                StopCoroutine(hitStopCoroutine);
                RestoreHitStop();
            }
            hitStopCoroutine = StartCoroutine(HitStopRoutine(smashHitStopDuration));
        }

        if (smashShakeDuration > 0f && smashShakeMagnitude > 0f)
        {
            float magnitude = isSmashReturn
                ? smashShakeMagnitude * 1.35f
                : smashShakeMagnitude;

            if (shakeCoroutine != null)
            {
                StopCoroutine(shakeCoroutine);
                ClearCameraShakeOffset();
            }
            shakeCoroutine = StartCoroutine(CameraShakeRoutine(smashShakeDuration, magnitude));
        }
    }

    private void SpawnDirectionalSmashBurst(
        Vector3 hitPoint,
        Vector2 direction,
        Color color,
        bool isSmashReturn
    )
    {
        GameObject root = new GameObject("SmashImpactBurst");
        root.transform.position = hitPoint;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        root.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Material mat = GetSmashSparkMaterial();

        // 1. 横に広がる衝撃波リング
        GameObject ringObj = new GameObject("ImpactWave");
        ringObj.transform.SetParent(root.transform, false);
        ringObj.transform.localScale = new Vector3(0.45f, 1.35f, 1f);

        ParticleSystem ringPs = ringObj.AddComponent<ParticleSystem>();
        ringPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var ringMain = ringPs.main;
        ringMain.duration = 0.28f;
        ringMain.loop = false;
        ringMain.playOnAwake = false;
        ringMain.startLifetime = 0.26f;
        ringMain.startSpeed = 0f;
        ringMain.startSize = isSmashReturn ? 2.6f : 2.1f;
        ringMain.startColor = color;
        ringMain.maxParticles = 1;

        var ringEmission = ringPs.emission;
        ringEmission.rateOverTime = 0f;
        ringEmission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

        var ringSize = ringPs.sizeOverLifetime;
        ringSize.enabled = true;
        ringSize.size = new ParticleSystem.MinMaxCurve(
            1f,
            AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1f)
        );

        ApplyFadeGradient(ringPs, color);

        ParticleSystemRenderer ringRenderer = ringObj.GetComponent<ParticleSystemRenderer>();
        ringRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        ringRenderer.sortingOrder = 145;
        ringRenderer.sharedMaterial = mat;
        ringPs.Play();

        // 2. 打球方向へ飛び散るスピード火花
        GameObject sparkObj = new GameObject("DirectionalSparks");
        sparkObj.transform.SetParent(root.transform, false);

        ParticleSystem sparkPs = sparkObj.AddComponent<ParticleSystem>();
        sparkPs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var sparkMain = sparkPs.main;
        sparkMain.duration = 0.35f;
        sparkMain.loop = false;
        sparkMain.playOnAwake = false;
        sparkMain.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.36f);
        sparkMain.startSpeed = new ParticleSystem.MinMaxCurve(7f, 15f);
        sparkMain.startSize = new ParticleSystem.MinMaxCurve(0.16f, 0.34f);
        sparkMain.startColor = color;
        sparkMain.maxParticles = 28;

        var sparkEmission = sparkPs.emission;
        sparkEmission.rateOverTime = 0f;
        sparkEmission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)(isSmashReturn ? 24 : 18))
        });

        var sparkShape = sparkPs.shape;
        sparkShape.enabled = true;
        sparkShape.shapeType = ParticleSystemShapeType.Cone;
        sparkShape.angle = 38f;
        sparkShape.radius = 0.1f;
        sparkShape.rotation = new Vector3(0f, 90f, 0f);

        var sparkSize = sparkPs.sizeOverLifetime;
        sparkSize.enabled = true;
        sparkSize.size = new ParticleSystem.MinMaxCurve(
            1f,
            AnimationCurve.Linear(0f, 1f, 1f, 0f)
        );

        ApplyFadeGradient(sparkPs, color);

        ParticleSystemRenderer sparkRenderer = sparkObj.GetComponent<ParticleSystemRenderer>();
        sparkRenderer.renderMode = ParticleSystemRenderMode.Stretch;
        sparkRenderer.lengthScale = 3.2f;
        sparkRenderer.velocityScale = 0.08f;
        sparkRenderer.sortingOrder = 145;
        sparkRenderer.sharedMaterial = mat;
        sparkPs.Play();

        Destroy(root, 0.6f);
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        savedTimeScale = Time.timeScale;
        Time.timeScale = 0.05f;
        hitStopActive = true;

        yield return new WaitForSecondsRealtime(duration);

        RestoreHitStop();
        hitStopCoroutine = null;
    }

    private void RestoreHitStop()
    {
        if (!hitStopActive)
            return;

        if (Mathf.Approximately(Time.timeScale, 0.05f))
        {
            Time.timeScale = savedTimeScale;
        }
        hitStopActive = false;
    }

    private IEnumerator CameraShakeRoutine(float duration, float magnitude)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            shakeCoroutine = null;
            yield break;
        }

        shakenCameraTransform = cam.transform;
        float elapsed = 0f;

        while (elapsed < duration && shakenCameraTransform != null)
        {
            ClearCameraShakeOffset();

            float damping = 1f - (elapsed / duration);
            Vector2 random = Random.insideUnitCircle * (magnitude * damping);
            appliedShakeOffset = new Vector3(random.x, random.y, 0f);
            shakenCameraTransform.localPosition += appliedShakeOffset;

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        ClearCameraShakeOffset();
        shakeCoroutine = null;
    }

    private void ClearCameraShakeOffset()
    {
        if (shakenCameraTransform != null && appliedShakeOffset != Vector3.zero)
        {
            shakenCameraTransform.localPosition -= appliedShakeOffset;
        }
        appliedShakeOffset = Vector3.zero;
    }

    private static void ApplyFadeGradient(ParticleSystem ps, Color baseColor)
    {
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(baseColor, 0.35f),
                new GradientColorKey(baseColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.9f, 0.45f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);
    }

    private static Material GetSmashSparkMaterial()
    {
        if (smashSparkMaterial == null)
        {
            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    float t = Mathf.Clamp01(1f - dist / (center + 0.5f));
                    float alpha = t * t;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            tex.Apply();

            Shader shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Sprites/Default");
            }

            smashSparkMaterial = new Material(shader);
            smashSparkMaterial.mainTexture = tex;
            smashSparkMaterial.SetFloat("_Mode", 4f);
            smashSparkMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            smashSparkMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            smashSparkMaterial.SetInt("_ZWrite", 0);
            smashSparkMaterial.EnableKeyword("_ALPHABLEND_ON");
            smashSparkMaterial.renderQueue = 3000;
        }

        return smashSparkMaterial;
    }

    private void OnDisable()
    {
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
            hitStopCoroutine = null;
        }
        RestoreHitStop();

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }
        ClearCameraShakeOffset();
    }
}