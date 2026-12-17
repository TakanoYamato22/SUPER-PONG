using UnityEngine;
using UnityEditor;
using System.IO;

public static class SpaceShieldGenerator
{
    private const string Folder = "Assets/SpaceShield";

    [MenuItem("Tools/Space/Create Energy Shield")]
    public static void CreateShield()
    {
        Directory.CreateDirectory(Folder);

        // テクスチャ生成
        SaveTexture(
            CreateShieldTexture(),
            "ShieldTexture"
        );

        SaveTexture(
            CreateParticleTexture(),
            "ParticleTexture"
        );

        SaveTexture(
            CreateLightningTexture(),
            "LightningTexture"
        );

        AssetDatabase.Refresh();

        // Material生成
        Material shieldMaterial = CreateMaterial(
            "ShieldMaterial",
            "ShieldTexture"
        );

        Material particleMaterial = CreateMaterial(
            "ParticleMaterial",
            "ParticleTexture"
        );

        Material lightningMaterial = CreateMaterial(
            "LightningMaterial",
            "LightningTexture"
        );

        // Prefab本体
        GameObject root =
            new GameObject("SpaceEnergyShield");

        // エネルギー球体
        CreateSphere(
            root.transform,
            shieldMaterial
        );

        // 周囲の光の粒子
        CreateParticles(
            root.transform,
            particleMaterial
        );

        // 電撃
        CreateLightning(
            root.transform,
            lightningMaterial
        );

        // 電撃の火花
        CreateSparks(
            root.transform,
            particleMaterial
        );

        // Prefab保存
        string path =
            Folder + "/SpaceEnergyShield.prefab";

        PrefabUtility.SaveAsPrefabAsset(
            root,
            path
        );

        Object.DestroyImmediate(root);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject =
            AssetDatabase.LoadAssetAtPath<GameObject>(
                path
            );

        Debug.Log(
            "電撃付きエネルギーシールド生成完了！"
        );
    }

    // ========================================
    // テクスチャ保存
    // ========================================

    private static void SaveTexture(
        Texture2D texture,
        string textureName)
    {
        string path =
            Folder + "/" + textureName + ".png";

        File.WriteAllBytes(
            path,
            texture.EncodeToPNG()
        );

        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path);

        TextureImporter importer =
            AssetImporter.GetAtPath(path)
            as TextureImporter;

        if (importer != null)
        {
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;

            importer.wrapMode =
                TextureWrapMode.Clamp;

            importer.filterMode =
                FilterMode.Bilinear;

            importer.textureCompression =
                TextureImporterCompression.Uncompressed;

            importer.SaveAndReimport();
        }
    }

    // ========================================
    // エネルギー球体テクスチャ
    // ========================================

    private static Texture2D CreateShieldTexture()
    {
        int size = 512;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px =
                    x / (size - 1f) * 2f - 1f;

                float py =
                    y / (size - 1f) * 2f - 1f;

                float r = Mathf.Sqrt(
                    px * px + py * py
                );

                // 半透明の内側
                float body =
                    (1f - Mathf.SmoothStep(
                        0f,
                        1f,
                        Mathf.InverseLerp(
                            0.87f,
                            0.92f,
                            r
                        )
                    )) * 0.08f;

                // 外周の光
                float rim = Mathf.Exp(
                    -Mathf.Pow(
                        (r - 0.86f) / 0.025f,
                        2f
                    )
                );

                // 外側の発光
                float glow = Mathf.Exp(
                    -Mathf.Pow(
                        (r - 0.86f) / 0.075f,
                        2f
                    )
                ) * 0.35f;

                float angle =
                    Mathf.Atan2(py, px);

                float wave =
                    Mathf.Sin(
                        angle * 5f + r * 12f
                    ) * 0.5f + 0.5f;

                float alpha = Mathf.Clamp01(
                    body + rim * 0.9f + glow
                );

                alpha *= 0.8f + wave * 0.2f;

                Color color = Color.Lerp(
                    new Color(
                        0.35f,
                        0.25f,
                        1f
                    ),
                    new Color(
                        0.45f,
                        0.9f,
                        1f
                    ),
                    Mathf.Clamp01(
                        rim + wave * 0.3f
                    )
                );

                color.a = alpha;

                texture.SetPixel(
                    x,
                    y,
                    color
                );
            }
        }

        texture.Apply();

        return texture;
    }

    // ========================================
    // 光の粒子テクスチャ
    // ========================================

    private static Texture2D CreateParticleTexture()
    {
        int size = 64;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px =
                    x / (size - 1f) * 2f - 1f;

                float py =
                    y / (size - 1f) * 2f - 1f;

                float distance =
                    Mathf.Sqrt(px * px + py * py);

                float alpha = Mathf.Pow(
                    Mathf.Clamp01(
                        1f - distance
                    ),
                    2f
                );

                texture.SetPixel(
                    x,
                    y,
                    new Color(
                        1f,
                        1f,
                        1f,
                        alpha
                    )
                );
            }
        }

        texture.Apply();

        return texture;
    }

    // ========================================
    // 稲妻テクスチャ
    // ========================================

    private static Texture2D CreateLightningTexture()
    {
        int size = 256;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        Color[] pixels = new Color[size * size];

        Vector2[] points = new Vector2[]
        {
            new Vector2(25, 128),
            new Vector2(55, 160),
            new Vector2(70, 105),
            new Vector2(105, 145),
            new Vector2(125, 90),
            new Vector2(150, 155),
            new Vector2(175, 110),
            new Vector2(205, 150),
            new Vector2(230, 120)
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 pixel =
                    new Vector2(x, y);

                float distance =
                    float.MaxValue;

                for (int i = 0;
                     i < points.Length - 1;
                     i++)
                {
                    distance = Mathf.Min(
                        distance,
                        DistanceToSegment(
                            pixel,
                            points[i],
                            points[i + 1]
                        )
                    );
                }

                // 稲妻の枝
                distance = Mathf.Min(
                    distance,
                    DistanceToSegment(
                        pixel,
                        points[3],
                        new Vector2(115, 200)
                    )
                );

                distance = Mathf.Min(
                    distance,
                    DistanceToSegment(
                        pixel,
                        points[6],
                        new Vector2(190, 60)
                    )
                );

                // 白い電撃の中心
                float core = Mathf.Exp(
                    -Mathf.Pow(
                        distance / 1.8f,
                        2f
                    )
                );

                // 青紫色の発光
                float glow = Mathf.Exp(
                    -Mathf.Pow(
                        distance / 8f,
                        2f
                    )
                ) * 0.65f;

                Color color = Color.Lerp(
                    new Color(
                        0.3f,
                        0.45f,
                        1f
                    ),
                    new Color(
                        0.9f,
                        0.98f,
                        1f
                    ),
                    core
                );

                color.a = Mathf.Clamp01(
                    core + glow
                );

                pixels[y * size + x] = color;
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return texture;
    }

    private static float DistanceToSegment(
        Vector2 point,
        Vector2 start,
        Vector2 end)
    {
        Vector2 line = end - start;

        float t = Mathf.Clamp01(
            Vector2.Dot(
                point - start,
                line
            ) / Mathf.Max(
                line.sqrMagnitude,
                0.0001f
            )
        );

        return Vector2.Distance(
            point,
            start + line * t
        );
    }

    // ========================================
    // Material生成
    // ========================================

    private static Material CreateMaterial(
        string materialName,
        string textureName)
    {
        string path =
            Folder + "/" + materialName + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(
                path
            );

        if (material == null)
        {
            material = new Material(
                Shader.Find("Sprites/Default")
            );

            AssetDatabase.CreateAsset(
                material,
                path
            );
        }

        material.mainTexture =
            AssetDatabase.LoadAssetAtPath<Texture2D>(
                Folder + "/" + textureName + ".png"
            );

        EditorUtility.SetDirty(material);

        return material;
    }

    // ========================================
    // Particle System共通生成
    // ========================================

    private static ParticleSystem CreateSystem(
        Transform parent,
        string objectName,
        Material material,
        int sortingOrder)
    {
        GameObject obj =
            new GameObject(objectName);

        obj.transform.SetParent(
            parent,
            false
        );

        ParticleSystem ps =
            obj.AddComponent<ParticleSystem>();

        ps.Stop(
            true,
            ParticleSystemStopBehavior
                .StopEmittingAndClear
        );

        var main = ps.main;

        main.loop = true;
        main.prewarm = true;
        main.playOnAwake = true;

        main.gravityModifier = 0f;

        main.simulationSpace =
            ParticleSystemSimulationSpace.Local;

        main.scalingMode =
            ParticleSystemScalingMode.Hierarchy;

        var renderer =
            obj.GetComponent<ParticleSystemRenderer>();

        renderer.sharedMaterial = material;

        renderer.renderMode =
            ParticleSystemRenderMode.Billboard;

        renderer.sortingOrder = sortingOrder;

        return ps;
    }

    // ========================================
    // エネルギー球体
    // ========================================

    private static void CreateSphere(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "EnergySphere",
            material,
            100
        );

        var main = ps.main;

        main.duration = 4f;
        main.startLifetime = 4f;
        main.startSpeed = 0f;
        main.startSize = 4f;
        main.startColor = Color.white;
        main.maxParticles = 1;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        emission.SetBursts(
            new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(0f, 1)
            }
        );

        var shape = ps.shape;
        shape.enabled = false;

        // 明滅
        var color = ps.colorOverLifetime;
        color.enabled = true;

        color.color = CreateGradient(
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.75f, 0f),
                new GradientAlphaKey(1f, 0.5f),
                new GradientAlphaKey(0.75f, 1f)
            }
        );

        // 膨張・収縮
        var size = ps.sizeOverLifetime;
        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.98f),
                new Keyframe(0.5f, 1.02f),
                new Keyframe(1f, 0.98f)
            )
        );
    }

    // ========================================
    // 周囲を回転する粒子
    // ========================================

    private static void CreateParticles(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "EnergyParticles",
            material,
            102
        );

        var main = ps.main;

        main.duration = 5f;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                1f,
                2.5f
            );

        main.startSpeed = 0f;

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.05f,
                0.15f
            );

        main.startColor =
            new ParticleSystem.MinMaxGradient(
                new Color(0.3f, 0.7f, 1f, 1f),
                new Color(0.7f, 0.4f, 1f, 1f)
            );

        main.maxParticles = 200;

        var emission = ps.emission;
        emission.rateOverTime = 35f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 1.72f;
        shape.radiusThickness = 0.08f;

        // 周囲を回転
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;

        velocity.space =
            ParticleSystemSimulationSpace.Local;

        velocity.orbitalZ = 0.7f;

        var color = ps.colorOverLifetime;
        color.enabled = true;

        color.color = CreateGradient(
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.2f),
                new GradientAlphaKey(0.8f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            }
        );
    }

    // ========================================
    // ビリビリした電撃
    // ========================================

    private static void CreateLightning(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "ElectricLightning",
            material,
            105
        );

        var main = ps.main;

        main.duration = 3f;

        // 短時間で電撃を消す
        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.06f,
                0.16f
            );

        main.startSpeed = 0f;

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.65f,
                1.4f
            );

        // ランダムな向き
        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f,
                Mathf.PI * 2f
            );

        main.startColor = Color.white;
        main.maxParticles = 100;

        var emission = ps.emission;

        // 電撃の発生頻度
        emission.rateOverTime = 80f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 1.45f;
        shape.radiusThickness = 0.25f;

        // 電撃の点滅
        var color = ps.colorOverLifetime;
        color.enabled = true;

        color.color = CreateGradient(
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.2f, 0f),
                new GradientAlphaKey(1f, 0.1f),
                new GradientAlphaKey(0.8f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        // 電撃を細かく動かす
        var rotation = ps.rotationOverLifetime;

        rotation.enabled = true;

        rotation.z =
            new ParticleSystem.MinMaxCurve(
                -5f,
                5f
            );
    }

    // ========================================
    // 電撃から飛び散る火花
    // ========================================

    private static void CreateSparks(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "ElectricSparks",
            material,
            106
        );

        var main = ps.main;

        main.duration = 3f;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.1f,
                0.35f
            );

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(
                0.4f,
                1.5f
            );

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.025f,
                0.08f
            );

        main.startColor =
            new ParticleSystem.MinMaxGradient(
                new Color(0.3f, 0.7f, 1f, 1f),
                new Color(0.9f, 0.98f, 1f, 1f)
            );

        main.maxParticles = 150;

        var emission = ps.emission;

        emission.rateOverTime = 55f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 1.72f;
        shape.radiusThickness = 0.05f;

        var color = ps.colorOverLifetime;
        color.enabled = true;

        color.color = CreateGradient(
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.8f, 0.3f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        var renderer =
            ps.GetComponent<ParticleSystemRenderer>();

        renderer.renderMode =
            ParticleSystemRenderMode.Stretch;

        renderer.lengthScale = 2f;
        renderer.velocityScale = 0.15f;
    }

    // ========================================
    // Gradient共通生成
    // ========================================

    private static Gradient CreateGradient(
        GradientAlphaKey[] alphaKeys)
    {
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(
                    Color.white,
                    0f
                ),
                new GradientColorKey(
                    Color.white,
                    1f
                )
            },
            alphaKeys
        );

        return gradient;
    }
}