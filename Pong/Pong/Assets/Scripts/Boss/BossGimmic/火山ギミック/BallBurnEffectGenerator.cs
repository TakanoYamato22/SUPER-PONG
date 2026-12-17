using UnityEngine;
using UnityEditor;
using System.IO;

public static class BallBurnEffectGenerator
{
    private const string Folder = "Assets/BallBurnEffect";

    [MenuItem("Tools/Ball/Create Burn Effect")]
    public static void CreateBurnEffect()
    {
        Directory.CreateDirectory(Folder);

        Material flameMaterial =
            CreateMaterial("BurnFlame", 0);

        Material sparkMaterial =
            CreateMaterial("BurnSpark", 1);

        Material glowMaterial =
            CreateMaterial("BurnGlow", 2);

        GameObject root =
            new GameObject("BallBurnEffect");

        CreateFlameAura(root.transform, flameMaterial);
        CreateFlameTrail(root.transform, flameMaterial);
        CreateFireSparks(root.transform, sparkMaterial);
        CreateFireGlow(root.transform, glowMaterial);

        string path =
            Folder + "/BallBurnEffect.prefab";

        PrefabUtility.SaveAsPrefabAsset(root, path);

        Object.DestroyImmediate(root);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject =
            AssetDatabase.LoadAssetAtPath<GameObject>(path);

        Debug.Log("Ballやけどエフェクト生成完了！");
    }

    // ========================================
    // テクスチャ・マテリアル生成
    // ========================================

    private static Material CreateMaterial(
        string materialName,
        int type)
    {
        int size = 32;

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

                Color color = Color.clear;

                // 炎テクスチャ
                if (type == 0)
                {
                    float width =
                        Mathf.Lerp(
                            0.8f,
                            0.05f,
                            Mathf.Clamp01((py + 1f) * 0.5f)
                        );

                    float wave =
                        Mathf.Sin(py * 7f) * 0.12f;

                    float horizontal =
                        Mathf.Abs(px + wave);

                    float alpha =
                        Mathf.Clamp01(
                            (width - horizontal) * 5f
                        );

                    alpha *= Mathf.Clamp01(
                        (1f - Mathf.Abs(py)) * 5f
                    );

                    color = new Color(
                        1f, 1f, 1f, alpha
                    );
                }

                // ドット状の火の粉
                else if (type == 1)
                {
                    if (Mathf.Abs(px) < 0.65f &&
                        Mathf.Abs(py) < 0.65f)
                    {
                        color = Color.white;
                    }
                }

                // 発光
                else
                {
                    float alpha = Mathf.Pow(
                        Mathf.Clamp01(1f - distance),
                        2f
                    );

                    color = new Color(
                        1f, 1f, 1f, alpha
                    );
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

            importer.filterMode =
                type == 2
                    ? FilterMode.Bilinear
                    : FilterMode.Point;

            importer.wrapMode =
                TextureWrapMode.Clamp;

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
    // Particle System共通設定
    // ========================================

    private static ParticleSystem CreateSystem(
        Transform parent,
        string objectName,
        Material material,
        int sortingOrder,
        bool worldSpace)
    {
        GameObject obj =
            new GameObject(objectName);

        obj.transform.SetParent(parent, false);

        ParticleSystem ps =
            obj.AddComponent<ParticleSystem>();

        ps.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        var main = ps.main;

        main.duration = 3f;
        main.loop = true;
        main.prewarm = !worldSpace;
        main.playOnAwake = true;
        main.gravityModifier = 0f;
        main.maxParticles = 300;

        main.simulationSpace =
            worldSpace
                ? ParticleSystemSimulationSpace.World
                : ParticleSystemSimulationSpace.Local;

        main.scalingMode =
            ParticleSystemScalingMode.Hierarchy;

        var renderer =
            ps.GetComponent<ParticleSystemRenderer>();

        renderer.sharedMaterial = material;

        renderer.renderMode =
            ParticleSystemRenderMode.Billboard;

        renderer.sortingOrder = sortingOrder;

        return ps;
    }

    // ========================================
    // 炎の色
    // ========================================

    private static void SetFireColor(
        ParticleSystem ps)
    {
        var color = ps.colorOverLifetime;

        color.enabled = true;

        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(
                    new Color(1f, 0.95f, 0.4f),
                    0f
                ),

                new GradientColorKey(
                    new Color(1f, 0.55f, 0.05f),
                    0.3f
                ),

                new GradientColorKey(
                    new Color(1f, 0.15f, 0f),
                    0.75f
                ),

                new GradientColorKey(
                    new Color(0.5f, 0.02f, 0f),
                    1f
                )
            },

            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(1f, 0.2f),
                new GradientAlphaKey(0.6f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        color.color = gradient;
    }

    // ========================================
    // 粒子を徐々に縮小
    // ========================================

    private static void SetShrink(
        ParticleSystem ps)
    {
        var size = ps.sizeOverLifetime;

        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.8f),
                new Keyframe(0.2f, 1f),
                new Keyframe(1f, 0f)
            )
        );
    }

    // ========================================
    // Ballの周囲を包む炎
    // ========================================

    private static void CreateFlameAura(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "FlameAura",
            material,
            151,
            false
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.18f, 0.4f
            );

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(
                0.2f, 0.8f
            );

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.25f, 0.5f
            );

        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f, Mathf.PI * 2f
            );

        main.startColor = Color.white;

        var emission = ps.emission;

        emission.rateOverTime = 85f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 0.22f;
        shape.radiusThickness = 0.4f;

        SetFireColor(ps);
        SetShrink(ps);
    }

    // ========================================
    // Ballが移動した跡に残る炎
    // ========================================

    private static void CreateFlameTrail(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "FlameTrail",
            material,
            149,
            true
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.12f, 0.3f
            );

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(
                0.1f, 0.5f
            );

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.2f, 0.45f
            );

        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f, Mathf.PI * 2f
            );

        main.startColor = Color.white;

        var emission = ps.emission;

        emission.rateOverTime = 65f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 0.12f;

        SetFireColor(ps);
        SetShrink(ps);
    }

    // ========================================
    // 飛び散る火の粉
    // ========================================

    private static void CreateFireSparks(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "FireSparks",
            material,
            152,
            true
        );

        var main = ps.main;

        main.startLifetime =
            new ParticleSystem.MinMaxCurve(
                0.2f, 0.55f
            );

        main.startSpeed =
            new ParticleSystem.MinMaxCurve(
                0.5f, 2f
            );

        main.startSize =
            new ParticleSystem.MinMaxCurve(
                0.025f, 0.08f
            );

        main.startRotation =
            new ParticleSystem.MinMaxCurve(
                0f, Mathf.PI * 2f
            );

        main.startColor = Color.white;

        var emission = ps.emission;

        emission.rateOverTime = 40f;

        var shape = ps.shape;

        shape.enabled = true;

        shape.shapeType =
            ParticleSystemShapeType.Circle;

        shape.radius = 0.25f;
        shape.radiusThickness = 0.3f;

        SetFireColor(ps);
        SetShrink(ps);
    }

    // ========================================
    // Ballの周囲の発光
    // ========================================

    private static void CreateFireGlow(
        Transform parent,
        Material material)
    {
        ParticleSystem ps = CreateSystem(
            parent,
            "FireGlow",
            material,
            148,
            false
        );

        var main = ps.main;

        main.startLifetime = 1f;
        main.startSpeed = 0f;
        main.startSize = 1.3f;
        main.maxParticles = 2;

        main.startColor =
            new Color(1f, 0.3f, 0.02f, 0.65f);

        var emission = ps.emission;

        emission.rateOverTime = 1f;

        var shape = ps.shape;

        shape.enabled = false;

        var size = ps.sizeOverLifetime;

        size.enabled = true;

        size.size = new ParticleSystem.MinMaxCurve(
            1f,
            new AnimationCurve(
                new Keyframe(0f, 0.9f),
                new Keyframe(0.5f, 1.1f),
                new Keyframe(1f, 0.9f)
            )
        );
    }
}