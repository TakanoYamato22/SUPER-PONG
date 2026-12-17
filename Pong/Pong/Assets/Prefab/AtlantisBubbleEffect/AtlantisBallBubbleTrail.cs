using UnityEngine;

public class AtlantisBallBubbleTrail : MonoBehaviour
{
    [Header("追従対象（空欄ならBallタグ / AtlantisBallを自動検索）")]
    [SerializeField] private Transform targetBall;

    [Header("ドット絵泡マテリアル")]
    [SerializeField] private Material bubbleMaterial;

    [Header("泡の発生設定")]
    [SerializeField] private float emitDistance = 0.28f;
    [SerializeField] private float spawnScatterRadius = 0.14f;
    [SerializeField] private float minBubbleSize = 0.14f;
    [SerializeField] private float maxBubbleSize = 0.28f;

    [Header("寿命・フェード設定（1.5秒で消え始める）")]
    [SerializeField] private float fadeStartTime = 1.5f;
    [SerializeField] private float fadeDuration = 0.6f;

    [Header("浮上・揺らぎ設定")]
    [SerializeField] private float floatUpSpeedMin = 0.35f;
    [SerializeField] private float floatUpSpeedMax = 0.75f;
    [SerializeField] private float wobbleStrength = 0.28f;
    [SerializeField] private float wobbleFrequency = 1.8f;

    [Header("表示設定")]
    [SerializeField] private Color bubbleColor = new Color(0.8f, 0.96f, 1f, 0.95f);
    [SerializeField] private int sortingOrder = -1;
    [SerializeField] private int maxParticles = 200;

    private ParticleSystem bubbleParticleSystem;
    private Rigidbody2D targetRb;
    private Vector2 lastEmitPosition;
    private Vector2 previousBallPosition;
    private bool initialized;
    private float nextSearchTime;

    private static Material fallbackMaterial;

    private void Awake()
    {
        SetupParticleSystem();
    }

    private void Start()
    {
        FindTargetBall();
    }

    private void LateUpdate()
    {
        if (targetBall == null)
        {
            if (Time.time >= nextSearchTime)
            {
                FindTargetBall();
                nextSearchTime = Time.time + 0.5f;
            }
            return;
        }

        if (!targetBall.gameObject.activeInHierarchy)
        {
            initialized = false;
            return;
        }

        Vector2 currentPos = targetRb != null
            ? targetRb.position
            : (Vector2)targetBall.position;

        if (!initialized)
        {
            previousBallPosition = currentPos;
            lastEmitPosition = currentPos;
            initialized = true;
            return;
        }

        // リセット等で大きくワープした場合は軌道を引かない
        if (Vector2.Distance(currentPos, previousBallPosition) > 3.5f)
        {
            previousBallPosition = currentPos;
            lastEmitPosition = currentPos;
            return;
        }

        float distSinceEmit = Vector2.Distance(currentPos, lastEmitPosition);
        if (distSinceEmit >= emitDistance)
        {
            int count = Mathf.Min(4, Mathf.FloorToInt(distSinceEmit / emitDistance));
            Vector2 start = lastEmitPosition;

            for (int i = 1; i <= count; i++)
            {
                float t = (float)i / count;
                Vector2 spawnPos = Vector2.Lerp(start, currentPos, t);
                EmitSingleBubble(spawnPos);
            }

            lastEmitPosition = currentPos;
        }

        previousBallPosition = currentPos;
    }

    private void EmitSingleBubble(Vector2 basePos)
    {
        if (bubbleParticleSystem == null)
            return;

        Vector2 jitter = Random.insideUnitCircle * spawnScatterRadius;
        float upSpeed = Random.Range(floatUpSpeedMin, floatUpSpeedMax);
        float sideSpeed = Random.Range(-0.22f, 0.22f);
        float totalLifetime = Mathf.Max(0.2f, fadeStartTime + fadeDuration);

        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
        {
            position = new Vector3(basePos.x + jitter.x, basePos.y + jitter.y, 0f),
            velocity = new Vector3(sideSpeed, upSpeed, 0f),
            startSize = Random.Range(minBubbleSize, maxBubbleSize),
            startLifetime = totalLifetime,
            startColor = bubbleColor
        };

        bubbleParticleSystem.Emit(emitParams, 1);
    }

    private void FindTargetBall()
    {
        if (targetBall != null)
        {
            targetRb = targetBall.GetComponent<Rigidbody2D>();
            return;
        }

        GameObject tagged = GameObject.FindWithTag("Ball");
        if (tagged != null)
        {
            targetBall = tagged.transform;
            targetRb = tagged.GetComponent<Rigidbody2D>();
            return;
        }

        GameObject named = GameObject.Find("AtlantisBall");
        if (named != null)
        {
            targetBall = named.transform;
            targetRb = named.GetComponent<Rigidbody2D>();
        }
    }

    private void SetupParticleSystem()
    {
        GameObject child = new GameObject("BubbleParticles");
        child.transform.SetParent(transform, false);

        bubbleParticleSystem = child.AddComponent<ParticleSystem>();
        bubbleParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        float totalLifetime = Mathf.Max(0.2f, fadeStartTime + fadeDuration);
        float fadeRatio = Mathf.Clamp(fadeStartTime / totalLifetime, 0.05f, 0.95f);

        var main = bubbleParticleSystem.main;
        main.duration = 1f;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = totalLifetime;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(minBubbleSize, maxBubbleSize);
        main.startColor = bubbleColor;
        main.maxParticles = maxParticles;

        var emission = bubbleParticleSystem.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;

        var shape = bubbleParticleSystem.shape;
        shape.enabled = false;

        var noise = bubbleParticleSystem.noise;
        noise.enabled = true;
        noise.strength = wobbleStrength;
        noise.frequency = wobbleFrequency;
        noise.scrollSpeed = 0.6f;

        // 1.5秒（fadeRatio）までくっきり残り、その後グラデーションのように消える
        var colorOverLifetime = bubbleParticleSystem.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(bubbleColor, 0.25f),
                new GradientColorKey(bubbleColor, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.04f),
                new GradientAlphaKey(0.92f, fadeRatio),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        // ぽこっと少し膨らみながら消える
        var sizeOverLifetime = bubbleParticleSystem.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0f, 0.65f),
            new Keyframe(0.12f, 1.0f),
            new Keyframe(fadeRatio, 1.08f),
            new Keyframe(1f, 0.35f)
        );
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        ParticleSystemRenderer renderer = child.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = sortingOrder;
        renderer.sharedMaterial = bubbleMaterial != null ? bubbleMaterial : GetFallbackMaterial();

        bubbleParticleSystem.Play();
    }

    private static Material GetFallbackMaterial()
    {
        if (fallbackMaterial == null)
        {
            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;

            float c = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    if (dist >= 4.9f && dist <= 6.3f)
                    {
                        tex.SetPixel(x, y, new Color(0.76f, 0.96f, 1f, 0.92f));
                    }
                    else if (dist < 4.9f)
                    {
                        tex.SetPixel(x, y, new Color(0.51f, 0.86f, 1f, 0.22f));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.SetPixel(4, 11, Color.white);
            tex.SetPixel(5, 11, Color.white);
            tex.SetPixel(4, 10, Color.white);
            tex.Apply();

            Shader shader = Shader.Find("Particles/Standard Unlit");
            if (shader == null)
                shader = Shader.Find("Sprites/Default");

            fallbackMaterial = new Material(shader);
            fallbackMaterial.mainTexture = tex;
            fallbackMaterial.SetFloat("_Mode", 2f);
            fallbackMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fallbackMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fallbackMaterial.SetInt("_ZWrite", 0);
            fallbackMaterial.EnableKeyword("_ALPHABLEND_ON");
            fallbackMaterial.renderQueue = 3000;
        }
        return fallbackMaterial;
    }
}
