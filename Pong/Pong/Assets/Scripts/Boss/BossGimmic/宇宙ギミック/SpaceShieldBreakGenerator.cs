using UnityEngine;
using UnityEditor;
using System.IO;

public static class SpaceShieldBreakGenerator
{
    private const string Folder = "Assets/SpaceShield";

    [MenuItem("Tools/Space/Create Shield Break Effect")]
    public static void CreateEffect()
    {
        Directory.CreateDirectory(Folder);

        Material shardMaterial = CreateMaterial(
            "BreakShard", 0
        );

        Material sparkMaterial = CreateMaterial(
            "BreakSpark", 1
        );

        Material ringMaterial = CreateMaterial(
            "BreakRing", 2
        );

        Material lightningMaterial = CreateMaterial(
            "BreakLightning", 3
        );

        GameObject root =
            new GameObject("SpaceShieldBreakEffect");

        CreateShards(root.transform, shardMaterial);
        CreateSparks(root.transform, sparkMaterial);
        CreateShockwave(root.transform, ringMaterial);
        CreateFlash(root.transform, sparkMaterial);
        CreateLightning(root.transform, lightningMaterial);

        string path =
            Folder + "/SpaceShieldBreakEffect.prefab";

        PrefabUtility.SaveAsPrefabAsset(root, path);

        Object.DestroyImmediate(root);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject =
            AssetDatabase.LoadAssetAtPath<GameObject>(path);

        Debug.Log("ÉVÅ[ÉãÉhîjâÛÉGÉtÉFÉNÉgê∂ê¨äÆóπÅI");
    }

    // ========================================
    // MaterialÅETextureê∂ê¨
    // ========================================

    private static Material CreateMaterial(
        string materialName,
        int type)
    {
        int size = 128;

        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        Vector2 a = new Vector2(-0.7f, -0.65f);
        Vector2 b = new Vector2(0.7f, -0.3f);
        Vector2 c = new Vector2(0.1f, 0.85f);

        Vector2[] lightningPoints =
        {
            new Vector2(-0.9f, 0.1f),
            new Vector2(-0.5f, 0.35f),
            new Vector2(-0.3f, -0.3f),
            new Vector2(0.1f, 0.25f),
            new Vector2(0.35f, -0.35f),
            new Vector2(0.9f, 0.1f)
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(
                    x / (size - 1f) * 2f - 1f,
                    y / (size - 1f) * 2f - 1f
                );

                float r = p.magnitude;

                Color color = Color.clear;

                // ÉKÉâÉXèÛÇÃîjï–
                if (type == 0)
                {
                    if (InsideTriangle(p, a, b, c))
                    {
                        float edge = Mathf.Min(
                            DistanceToSegment(p, a, b),
                            DistanceToSegment(p, b, c),
                            DistanceToSegment(p, c, a)
                        );

                        float brightness =
                            Mathf.Exp(-edge * 35f);

                        color = Color.Lerp(
                            new Color(0.3f, 0.5f, 1f, 0.65f),
                            new Color(0.9f, 1f, 1f, 1f),
                            brightness
                        );
                    }
                }

                // åıÅEâŒâ‘
                else if (type == 1)
                {
                    float alpha = Mathf.Pow(
                        Mathf.Clamp01(1f - r),
                        2f
                    );

                    color = new Color(
                        1f, 1f, 1f, alpha
                    );
                }

                // è’åÇîg
                else if (type == 2)
                {
                    float ring = Mathf.Exp(
                        -Mathf.Pow(
                            (r - 0.8f) / 0.035f,
                            2f
                        )
                    );

                    float glow = Mathf.Exp(
                        -Mathf.Pow(
                            (r - 0.8f) / 0.1f,
                            2f
                        )
                    ) * 0.4f;

                    color = new Color(
                        0.5f,
                        0.85f,
                        1f,
                        Mathf.Clamp01(ring + glow)
                    );
                }

                // ìdåÇ
                else if (type == 3)
                {
                    float distance = float.MaxValue;

                    for (int i = 0;
                         i < lightningPoints.Length - 1;
                         i++)
                    {
                        distance = Mathf.Min(
                            distance,
                            DistanceToSegment(
                                p,
                                lightningPoints[i],
                                lightningPoints[i + 1]
                            )
                        );
                    }

                    float core = Mathf.Exp(
                        -Mathf.Pow(distance / 0.025f, 2f)
                    );

                    float glow = Mathf.Exp(
                        -Mathf.Pow(distance / 0.09f, 2f)
                    ) * 0.6f;

                    color = Color.Lerp(
                        new Color(0.3f, 0.45f, 1f),
                        Color.white,
                        core
                    );

                    color.a = Mathf.Clamp01(core + glow);
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();

        string texturePath =
            Folder + "/" + materialName + ".png";

        File.WriteAllBytes(
            texturePath,
            texture.EncodeToPNG()
        );

        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(texturePath);

        TextureImporter importer =
            AssetImporter.GetAtPath(texturePath)
            as TextureImporter;

        if (importer != null)
        {
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;

            importer.textureCompression =
                TextureImporterCompression.Uncompressed;

            importer.SaveAndReimport();
        }

        string materialPath =
            Folder + "/" + materialName + ".mat";

        Material material =
            AssetDatabase.LoadAssetAtPath<Material>(
                materialPath
            );

        if (material == null)
        {
            material = new Material(
                Shader.Find("Sprites/Default")
            );

            AssetDatabase.CreateAsset(
                material,
                materialPath
            );
        }

        material.mainTexture =
            AssetDatabase.LoadAssetAtPath<Texture2D>(
                texturePath
            );

        EditorUtility.SetDirty(material);

        return material;
    }

    // ========================================
    // éOäpå`îªíË
    // ========================================

    private static float Cross(
        Vector2 a,
        Vector2 b,
        Vector2 c)
    {
        return
            (b.x - a.x) * (c.y - a.y) -
            (b.y - a.y) * (c.x - a.x);
    }

    private static bool InsideTriangle(
        Vector2 p,
        Vector2 a,
        Vector2 b,
        Vector2 c)
    {
        float d1 = Cross(a, b, p);
        float d2 = Cross(b, c, p);
        float d3 = Cross(c, a, p);

        bool negative =
            d1 < 0f || d2 < 0f || d3 < 0f;

        bool positive =
            d1 > 0f || d2 > 0f || d3 > 0f;

        return !(negative && positive);
    }

    private static float DistanceToSegment(
        Vector2 p,
        Vector2 a,
        Vector2 b)
    {
        Vector2 line = b - a;

        float t = Mathf.Clamp01(
            Vector2.Dot(p - a, line) /
            Mathf.Max(line.sqrMagnitude, 0.0001f)
        );

        return Vector2.Distance(
            p,
            a + line * t
        );
    }

    // ========================================
    // Particle Systemã§í ê›íË
    // ========================================

    private static ParticleSystem CreateSystem(
        Transform parent,
        string objectName,
        Material material,
        int count,
        int order)
    {
        GameObject obj = new GameObject(objectName);

        obj.transform.SetParent(parent, false);

        ParticleSystem ps =
            obj.AddComponent<ParticleSystem>();

        ps.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        var main = ps.main;

        main.duration = 1.5f;
        main.loop = false;
        main.prewarm = false;
        main.playOnAwake = true;
        main.gravityModifier = 0f;
        main.maxParticles = count;

        main.simulationSpace =
            ParticleSystemSimulationSpace.World;

        main.scalingMode =
            ParticleSystemScalingMode.Hierarchy;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        emission.SetBursts(
            new ParticleSystem.Burst[]
            {
                new ParticleSystem.Burst(
                    0f,
                    (short)count
                )
            }
        );

        var renderer =
            ps.GetComponent<ParticleSystemRenderer>();

        renderer.sharedMaterial = material;

        renderer.renderMode =
            ParticleSystemRenderMode.Billboard;

        renderer.sortingOrder = order;

        return ps;
    }

    // ========================================
    // â~å`Ç…îÚÇ—éUÇÈê›íË
    // ========================================

    private static void SetCircleShape(
        ParticleSystem ps,
        float radius)
    {
        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = radius;
        shape.radiusThickness = 0.05f;
    }

    // ========================================
    // èôÅXÇ…ìßñæâª
    // ========================================

    private static void SetFade(
        ParticleSystem ps)
    {
        var color = ps.colorOverLifetime;
        color.enabled = true;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.9f, 0.35f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        color.color = gradient;
    }

    // ========================================
    // ÉKÉâÉXèÛÇÃÉVÅ[ÉãÉhîjï–
    // ========================================

    private static void CreateShards(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "ShieldShards",
            material,
            55,
            110
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.5f, 1.2f);

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(2f, 5f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(0.15f, 0.45f);

        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f,
                Mathf.PI * 2f
            );

        main.startColor =
            new ParticleSystem.MinMaxGradient(
                new Color(0.5f, 0.8f, 1f),
                new Color(0.75f, 0.5f, 1f)
            );

        SetCircleShape(ps, 1.72f);

        var rotation = ps.rotationOverLifetime;

        rotation.enabled = true;

        rotation.z =
            new ParticleSystem.MinMaxCurve(-9f, 9f);

        SetFade(ps);
    }

    // ========================================
    // îÚÇ—éUÇÈâŒâ‘
    // ========================================

    private static void CreateSparks(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "ElectricSparks",
            material,
            100,
            112
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.15f, 0.6f);

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(3f, 9f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(0.03f, 0.12f);

        main.startColor =
            new ParticleSystem.MinMaxGradient(
                new Color(0.3f, 0.7f, 1f),
                Color.white
            );

        SetCircleShape(ps, 1.72f);

        SetFade(ps);

        var renderer =
            ps.GetComponent<ParticleSystemRenderer>();

        renderer.renderMode =
            ParticleSystemRenderMode.Stretch;

        renderer.lengthScale = 3f;
        renderer.velocityScale = 0.1f;
    }

    // ========================================
    // â~å`ÇÃè’åÇîg
    // ========================================

    private static void CreateShockwave(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "Shockwave",
            material,
            1,
            108
        );

        var main = ps.main;

        main.startLifetime = 0.5f;
        main.startSpeed = 0f;
        main.startSize = 8f;
        main.startColor = Color.white;

        var shape = ps.shape;
        shape.enabled = false;

        var size = ps.sizeOverLifetime;

        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.5f),
                new Keyframe(1f, 1f)
            )
        );

        SetFade(ps);
    }

    // ========================================
    // îjâÛéûÇÃëMåı
    // ========================================

    private static void CreateFlash(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "BreakFlash",
            material,
            1,
            114
        );

        var main = ps.main;

        main.startLifetime = 0.18f;
        main.startSpeed = 0f;
        main.startSize = 5f;

        main.startColor =
            new Color(0.65f, 0.9f, 1f, 0.8f);

        var shape = ps.shape;
        shape.enabled = false;

        SetFade(ps);
    }

    // ========================================
    // íeÇØÇÈìdåÇ
    // ========================================

    private static void CreateLightning(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "BreakLightning",
            material,
            18,
            113
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(0.08f, 0.3f);

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(1f, 3f);

        main.startSize =
            new ParticleSystem.MinMaxCurve(0.7f, 1.5f);

        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f,
                Mathf.PI * 2f
            );

        main.startColor = Color.white;

        SetCircleShape(ps, 1.72f);

        SetFade(ps);
    }
}