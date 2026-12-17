using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpaceWallWarpEffect : MonoBehaviour
{
    [Header("ワープする上下の境界")]
    [SerializeField] private Transform topWall;
    [SerializeField] private Transform bottomWall;

    [Header("ワープ位置の余白")]
    [SerializeField] private float warpOffset = 0.5f;

    [Header("ワープエフェクト")]
    [SerializeField] private bool enableEffect = true;

    [SerializeField] private Material ringMaterial;
    [SerializeField] private Material flashMaterial;
    [SerializeField] private Material sparkMaterial;

    [SerializeField]
    private Color topWarpColor =
        new Color(0.35f, 0.9f, 1f, 1f);

    [SerializeField]
    private Color bottomWarpColor =
        new Color(1f, 0.55f, 0.15f, 1f);

    [SerializeField] private int effectSortingOrder = 150;
    [SerializeField] private float effectDuration = 0.45f;

    private Rigidbody2D rb;
    private TrailRenderer trailRenderer;
    private CircleCollider2D circleCollider;

    private static Material defaultRingMaterial;
    private static Material defaultFlashMaterial;
    private static Material defaultSparkMaterial;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        trailRenderer =
            GetComponentInChildren<TrailRenderer>();

        circleCollider =
            GetComponent<CircleCollider2D>();
    }

    private void FixedUpdate()
    {
        if (rb == null ||
            topWall == null ||
            bottomWall == null)
        {
            return;
        }

        float topY = topWall.position.y;
        float bottomY = bottomWall.position.y;

        float ballRadius = circleCollider != null
            ? circleCollider.bounds.extents.y
            : 0f;

        Vector2 position = rb.position;
        Vector2 velocity = rb.linearVelocity;

        Vector3 departurePosition;

        Color departureColor;
        Color arrivalColor;

        // 上の壁を完全に通過した場合
        if (position.y - ballRadius > topY)
        {
            departurePosition = new Vector3(
                position.x,
                topY - ballRadius - warpOffset,
                transform.position.z
            );

            position.y =
                bottomY + ballRadius + warpOffset;

            departureColor = topWarpColor;
            arrivalColor = bottomWarpColor;
        }

        // 下の壁を完全に通過した場合
        else if (position.y + ballRadius < bottomY)
        {
            departurePosition = new Vector3(
                position.x,
                bottomY + ballRadius + warpOffset,
                transform.position.z
            );

            position.y =
                topY - ballRadius - warpOffset;

            departureColor = bottomWarpColor;
            arrivalColor = topWarpColor;
        }
        else
        {
            return;
        }

        // ワープ前のエフェクト
        if (enableEffect)
        {
            SpawnWarpEffect(
                departurePosition,
                departureColor,
                false
            );
        }

        // Ballをワープさせる
        rb.position = position;

        // 速度と進行方向を維持
        rb.linearVelocity = velocity;

        // ワープ時の軌跡を消す
        if (trailRenderer != null)
        {
            trailRenderer.Clear();
        }

        // ワープ後のエフェクト
        if (enableEffect)
        {
            Vector3 arrivalPosition = new Vector3(
                position.x,
                position.y,
                transform.position.z
            );

            SpawnWarpEffect(
                arrivalPosition,
                arrivalColor,
                true
            );
        }
    }

    // ========================================
    // ワープエフェクト生成
    // ========================================

    private void SpawnWarpEffect(
        Vector3 worldPosition,
        Color color,
        bool isArrival)
    {
        // Ballとは完全に独立したオブジェクト
        GameObject effectRoot = new GameObject(
            isArrival
                ? "WarpArrivalEffect"
                : "WarpDepartureEffect"
        );

        effectRoot.transform.position = worldPosition;

        Material ringMat = ringMaterial != null
            ? ringMaterial
            : GetDefaultMaterial(0);

        Material flashMat = flashMaterial != null
            ? flashMaterial
            : GetDefaultMaterial(1);

        Material sparkMat = sparkMaterial != null
            ? sparkMaterial
            : GetDefaultMaterial(2);

        CreateRingParticle(
            effectRoot.transform,
            ringMat,
            color,
            isArrival
        );

        CreateFlashParticle(
            effectRoot.transform,
            flashMat,
            color
        );

        CreateSparkParticles(
            effectRoot.transform,
            sparkMat,
            color,
            isArrival
        );

        // エフェクトだけを削除する
        Destroy(
            effectRoot,
            Mathf.Max(0.2f, effectDuration) + 0.5f
        );
    }

    // ========================================
    // リングエフェクト
    // ========================================

    private void CreateRingParticle(
        Transform parent,
        Material material,
        Color color,
        bool isArrival)
    {
        ParticleSystem ps = CreateParticleSystem(
            parent,
            "WarpRing",
            material
        );

        float lifetime = Mathf.Clamp(
            effectDuration,
            0.05f,
            0.35f
        );

        var main = ps.main;

        main.duration = lifetime;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = isArrival ? 2.2f : 1.8f;
        main.startColor = color;
        main.maxParticles = 1;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)1)
        });

        var shape = ps.shape;
        shape.enabled = false;

        var size = ps.sizeOverLifetime;
        size.enabled = true;

        AnimationCurve curve;

        if (isArrival)
        {
            curve = AnimationCurve.EaseInOut(
                0f, 0.25f,
                1f, 1f
            );
        }
        else
        {
            curve = AnimationCurve.EaseInOut(
                0f, 1f,
                1f, 0.15f
            );
        }

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            curve
        );

        ApplyFadeOut(ps);

        ps.Play();
    }

    // ========================================
    // 閃光エフェクト
    // ========================================

    private void CreateFlashParticle(
        Transform parent,
        Material material,
        Color color)
    {
        ParticleSystem ps = CreateParticleSystem(
            parent,
            "WarpFlash",
            material
        );

        float lifetime = Mathf.Clamp(
            effectDuration,
            0.05f,
            0.22f
        );

        var main = ps.main;

        main.duration = lifetime;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = lifetime;
        main.startSpeed = 0f;
        main.startSize = 2f;

        main.startColor = Color.Lerp(
            color,
            Color.white,
            0.5f
        );

        main.maxParticles = 1;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)1)
        });

        var shape = ps.shape;
        shape.enabled = false;

        var size = ps.sizeOverLifetime;
        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            AnimationCurve.Linear(0f, 1f, 1f, 0f)
        );

        ApplyFadeOut(ps);

        ps.Play();
    }

    // ========================================
    // ドット粒子エフェクト
    // ========================================

    private void CreateSparkParticles(
        Transform parent,
        Material material,
        Color color,
        bool isArrival)
    {
        ParticleSystem ps = CreateParticleSystem(
            parent,
            "WarpSparks",
            material
        );

        float duration = Mathf.Max(
            0.2f,
            effectDuration
        );

        var main = ps.main;

        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.2f,
                duration
            );

        main.startSpeed = isArrival
            ? new ParticleSystem.MinMaxCurve(3.5f, 7.5f)
            : new ParticleSystem.MinMaxCurve(2f, 5f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.14f,
                0.28f
            );

        main.startColor = color;
        main.maxParticles = 20;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)18)
        });

        var shape = ps.shape;

        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.15f;

        var size = ps.sizeOverLifetime;

        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            AnimationCurve.Linear(0f, 1f, 1f, 0f)
        );

        ApplyFadeOut(ps);

        ps.Play();
    }

    // ========================================
    // ParticleSystem共通生成
    // ========================================

    private ParticleSystem CreateParticleSystem(
        Transform parent,
        string objectName,
        Material material)
    {
        GameObject child = new GameObject(objectName);

        child.transform.SetParent(parent, false);

        ParticleSystem ps =
            child.AddComponent<ParticleSystem>();

        ps.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        var main = ps.main;

        main.playOnAwake = false;
        main.loop = false;
        main.gravityModifier = 0f;
        main.stopAction = ParticleSystemStopAction.None;

        main.simulationSpace =
            ParticleSystemSimulationSpace.World;

        ParticleSystemRenderer particleRenderer =
            child.GetComponent<ParticleSystemRenderer>();

        if (particleRenderer != null)
        {
            particleRenderer.renderMode =
                ParticleSystemRenderMode.Billboard;

            particleRenderer.sortingOrder =
                effectSortingOrder;

            if (material != null)
            {
                particleRenderer.sharedMaterial = material;
            }
        }

        return ps;
    }

    // ========================================
    // フェードアウト
    // ========================================

    private void ApplyFadeOut(ParticleSystem ps)
    {
        var colorModule = ps.colorOverLifetime;

        colorModule.enabled = true;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.85f, 0.4f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        colorModule.color =
            new ParticleSystem.MinMaxGradient(gradient);
    }

    // ========================================
    // ドット絵マテリアル自動生成
    // ========================================

    private static Material GetDefaultMaterial(int type)
    {
        if (type == 0 && defaultRingMaterial != null)
            return defaultRingMaterial;

        if (type == 1 && defaultFlashMaterial != null)
            return defaultFlashMaterial;

        if (type == 2 && defaultSparkMaterial != null)
            return defaultSparkMaterial;

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            shader = Shader.Find("Particles/Standard Unlit");
        }

        if (shader == null)
        {
            Debug.LogWarning(
                "ワープエフェクト用Shaderが見つかりません。"
            );

            return null;
        }

        int textureSize = type == 2 ? 4 : 16;

        Texture2D texture = new Texture2D(
            textureSize,
            textureSize,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        float center = (textureSize - 1) * 0.5f;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                Color pixelColor = Color.clear;

                float dx = Mathf.Abs(x - center);
                float dy = Mathf.Abs(y - center);

                // リング
                if (type == 0)
                {
                    float distance = Mathf.Sqrt(
                        dx * dx + dy * dy
                    );

                    if (distance >= 5.2f &&
                        distance <= 7.2f)
                    {
                        pixelColor = Color.white;
                    }
                }

                // 星型の閃光
                else if (type == 1)
                {
                    bool horizontal =
                        dy <= 0.5f && dx <= 6.5f;

                    bool vertical =
                        dx <= 0.5f && dy <= 6.5f;

                    bool core =
                        dx + dy <= 3f;

                    if (horizontal || vertical || core)
                    {
                        pixelColor = Color.white;
                    }
                }

                // 四角いドット
                else
                {
                    pixelColor = Color.white;
                }

                texture.SetPixel(x, y, pixelColor);
            }
        }

        texture.Apply();

        Material material = new Material(shader);

        material.mainTexture = texture;
        material.renderQueue = 3000;

        if (type == 0)
        {
            defaultRingMaterial = material;
        }
        else if (type == 1)
        {
            defaultFlashMaterial = material;
        }
        else
        {
            defaultSparkMaterial = material;
        }

        return material;
    }
}