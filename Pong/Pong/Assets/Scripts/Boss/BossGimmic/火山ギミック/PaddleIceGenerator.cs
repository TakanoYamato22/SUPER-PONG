using UnityEngine;
using UnityEditor;
using System.IO;

public static class PaddleIceGenerator
{
    [MenuItem("Tools/Paddle/Create Ice Aura")]
    public static void Create()
    {
        const string folder = "Assets/PaddleIce";
        Directory.CreateDirectory(folder);
        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float u = (x - 31.5f) / 31.5f;
                float v = (y - 31.5f) / 31.5f;
                float r = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.Pow(Mathf.Clamp01(1 - r), 1.2f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        tex.Apply();
        string path = folder + "/Frost.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.Refresh();
        var shader = Shader.Find("Sprites/Default");
        if (shader == null) { Debug.LogError("Sprites/Default shader not found."); return; }
        var mat = new Material(shader);
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        mat.renderQueue = 3000;
        string matPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/Frost.mat");
        AssetDatabase.CreateAsset(mat, matPath);
        var root = new GameObject("PaddleIceAura");
        Make(root, mat, false);
        Make(root, CreateCrystalMaterial(folder, shader), true);
        string prefabPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/PaddleIceAura.prefab");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
    }

    static Material CreateCrystalMaterial(string folder, Shader shader)
    {
        var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float u = (x - 31.5f) / 31.5f;
                float v = (y - 31.5f) / 31.5f;
                float d = Mathf.Abs(u) / .48f + Mathf.Abs(v) / .94f;
                float a = Mathf.Clamp01((1f - d) * 20f);
                float light = u < 0 ? 1f : .65f;
                tex.SetPixel(x, y, new Color(light, light, 1f, a));
            }
        tex.Apply();
        string path = folder + "/Crystal.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.Refresh();
        var mat = new Material(shader);
        mat.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        mat.renderQueue = 3000;
        AssetDatabase.CreateAsset(mat, AssetDatabase.GenerateUniqueAssetPath(folder + "/Crystal.mat"));
        return mat;
    }

    static void Make(GameObject root, Material mat, bool sparks)
    {
        var go = new GameObject(sparks ? "IceCrystals" : "FrostMist");
        go.transform.SetParent(root.transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.5f, sparks ? 1.4f : .9f);
        main.startSpeed = 0f;
        main.startSize = sparks ? new ParticleSystem.MinMaxCurve(.09f, .19f) : new ParticleSystem.MinMaxCurve(.22f, .44f);
        main.startColor = Color.white;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.maxParticles = 300;
        var emission = ps.emission;
        emission.rateOverTime = sparks ? 24 : 95;
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(.42f, 2f, .01f);
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = false;
        velocity.x = new ParticleSystem.MinMaxCurve(-.45f, .45f);
        velocity.y = new ParticleSystem.MinMaxCurve(-.25f, .55f);
        velocity.z = new ParticleSystem.MinMaxCurve(-.001f, .001f);
        velocity.enabled = true;
        var colors = ps.colorOverLifetime;
        colors.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(new Color(.9f, 1f, 1f), 0), new GradientColorKey(new Color(.25f, .8f, 1f), .35f), new GradientColorKey(new Color(.12f, .4f, .9f), 1) }, new[] { new GradientAlphaKey(sparks ? .95f : .35f, 0), new GradientAlphaKey(sparks ? .9f : .4f, .3f), new GradientAlphaKey(0, 1) });
        colors.color = gradient;
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, .7f), new Keyframe(.3f, 1f), new Keyframe(1, 0f)));
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;
        renderer.sortingOrder = sparks ? 102 : 100;
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }
}
