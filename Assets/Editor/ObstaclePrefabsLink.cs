using System.IO;
using UnityEditor;
using UnityEngine;

public static class ObstacleDataLinker
{

    [MenuItem("Tools/Dino/Attach ObstacleData to Referenced Prefabs")]
    public static void AttachDataToReferencedPrefabs()
    {
        string[] guids = AssetDatabase.FindAssets("t:ObstacleData");
        int updatedPrefabs = 0;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            ObstacleData data = AssetDatabase.LoadAssetAtPath<ObstacleData>(assetPath);

            if (data == null || data.prefab == null)
            {
                continue;
            }

            string prefabPath = AssetDatabase.GetAssetPath(data.prefab);
            if (string.IsNullOrEmpty(prefabPath) || !prefabPath.EndsWith(".prefab"))
            {
                Debug.LogWarning($"[ObstacleDataLinker] '{data.name}' references a non-prefab object.", data);
                continue;
            }

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Obstacle obstacleComp = prefabRoot.GetComponent<Obstacle>();
                if (obstacleComp == null)
                {
                    obstacleComp = prefabRoot.AddComponent<Obstacle>();
                }

                obstacleComp.SetData(data);
                EditorUtility.SetDirty(obstacleComp);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
                updatedPrefabs++;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[ObstacleDataLinker] Linked ObstacleData to {updatedPrefabs} prefab(s).");
    }

    [MenuItem("Tools/Dino/Create & Attach ObstacleData from Selected Prefabs")]
    public static void CreateAndAttachFromSelectedPrefabs()
    {
        int createdCount = 0;

        foreach (Object obj in Selection.objects)
        {
            string prefabPath = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(prefabPath) || !prefabPath.EndsWith(".prefab"))
            {
                continue;
            }

            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefabAsset == null) continue;

            string folder = Path.GetDirectoryName(prefabPath);
            string dataPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(folder, $"{prefabAsset.name}_Data.asset"));

            ObstacleData newData = ScriptableObject.CreateInstance<ObstacleData>();
            newData.obstacleName = prefabAsset.name;
            newData.prefab = prefabAsset;

            AssetDatabase.CreateAsset(newData, dataPath);

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Obstacle obstacleComp = prefabRoot.GetComponent<Obstacle>();
                if (obstacleComp == null)
                {
                    obstacleComp = prefabRoot.AddComponent<Obstacle>();
                }

                obstacleComp.SetData(newData);
                EditorUtility.SetDirty(obstacleComp);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
                createdCount++;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[ObstacleDataLinker] Created and attached ObstacleData for {createdCount} prefab(s).");
    }
}