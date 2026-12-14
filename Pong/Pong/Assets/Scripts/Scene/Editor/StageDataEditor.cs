using UnityEditor;

[CustomEditor(typeof(StageData))]
public class StageDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SerializedProperty sceneAsset = serializedObject.FindProperty("sceneAsset");
        SerializedProperty scenePath = serializedObject.FindProperty("scenePath");
        string path = sceneAsset.objectReferenceValue != null
            ? AssetDatabase.GetAssetPath(sceneAsset.objectReferenceValue)
            : string.Empty;

        if (scenePath.stringValue != path)
        {
            scenePath.stringValue = path;
            serializedObject.ApplyModifiedProperties();
        }
    }
}
