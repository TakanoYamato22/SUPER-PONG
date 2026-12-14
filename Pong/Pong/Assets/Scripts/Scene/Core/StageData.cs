using UnityEngine;

[CreateAssetMenu(menuName = "Pong/Stage Data")]
public class StageData : ScriptableObject
{
    [SerializeField] private string displayName;
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset sceneAsset;
#endif
    [SerializeField, HideInInspector] private string scenePath;
    [SerializeField] private GameMode gameMode;
    [SerializeField] private Sprite stageImage;
    [SerializeField] private bool isPublished;

    public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
    public string ScenePath => scenePath;
    public GameMode GameMode => gameMode;
    public Sprite StageImage => stageImage;
    public bool IsPublished => isPublished;
}
