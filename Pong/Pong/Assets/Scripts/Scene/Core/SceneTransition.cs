using UnityEngine;
using UnityEngine.SceneManagement;

internal static class SceneTransition
{
    private static AsyncOperation pendingLoad;
    internal static bool IsLoading => pendingLoad != null && !pendingLoad.isDone;

    public static bool TryLoad(string scenePath, Object context)
    {
        if (IsLoading)
            return false;

        int buildIndex = SceneUtility.GetBuildIndexByScenePath(scenePath);
        if (buildIndex < 0)
        {
            Debug.LogError($"シーンがビルドのシーン一覧に登録されていません。パス: {scenePath}", context);
            return false;
        }

        try
        {
            pendingLoad = SceneManager.LoadSceneAsync(buildIndex);
            if (pendingLoad != null)
                return true;

            Debug.LogError($"シーンの読み込みを開始できませんでした。パス: {scenePath}", context);
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"シーンの読み込みを開始できませんでした。パス: {scenePath}\n{exception}", context);
        }

        return false;
    }
}
