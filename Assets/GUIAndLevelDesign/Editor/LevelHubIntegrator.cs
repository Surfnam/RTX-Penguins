#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelHubIntegrator
{
    private const string LevelScenePath = "Assets/Scenes/LabyrinthFloor01.unity";
    private const string HubScenePath = "Assets/Scenes/IntroTutorial.unity";
    private const string LevelSceneName = "LabyrinthFloor01";

    [MenuItem("RTX Penguins/Integrate Original Labyrinth Level")]
    public static void Integrate()
    {
        AddLevelToBuildSettings();

        Scene hub = EditorSceneManager.OpenScene(HubScenePath, OpenSceneMode.Single);
        LevelPortal existing = Object.FindObjectsByType<LevelPortal>(FindObjectsSortMode.None)
            .FirstOrDefault(portal => portal.targetSceneName == LevelSceneName);

        if (existing != null && PrefabUtility.GetOutermostPrefabInstanceRoot(existing.gameObject) == null)
        {
            Object.DestroyImmediate(existing.transform.root.gameObject);
            existing = null;
        }

        if (existing == null)
        {
            GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/Sealed Exit Goal.prefab");
            Require(portalPrefab != null, "Could not load the sealed-exit portal prefab.");

            GameObject portalRoot = (GameObject)PrefabUtility.InstantiatePrefab(portalPrefab, hub);
            portalRoot.name = "OriginalLabyrinthPortal";
            portalRoot.transform.SetPositionAndRotation(
                new Vector3(0f, -0.01f, -100f),
                Quaternion.identity);

            MenuStateTrigger menuTrigger = portalRoot.GetComponentInChildren<MenuStateTrigger>(true);
            Require(menuTrigger != null, "The portal prefab is missing its trigger component.");
            GameObject triggerObject = menuTrigger.gameObject;
            Object.DestroyImmediate(menuTrigger, true);

            PortalAppearance appearance = portalRoot.GetComponent<PortalAppearance>();
            if (appearance != null)
            {
                Object.DestroyImmediate(appearance, true);
            }

            LevelPortal portal = triggerObject.AddComponent<LevelPortal>();
            portal.targetSceneName = LevelSceneName;
            portal.levelCompletedIndex = 0;
            portal.requiredPieces = 4;
        }

        EditorSceneManager.MarkSceneDirty(hub);
        EditorSceneManager.SaveScene(hub);
        AssetDatabase.SaveAssets();
        Validate();
    }

    [MenuItem("RTX Penguins/Validate Original Labyrinth Integration")]
    public static void Validate()
    {
        Require(EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == LevelScenePath),
            "LabyrinthFloor01 is not enabled in Build Settings.");

        Scene hub = EditorSceneManager.OpenScene(HubScenePath, OpenSceneMode.Single);
        LevelPortal[] matchingPortals = Object.FindObjectsByType<LevelPortal>(FindObjectsSortMode.None)
            .Where(portal => portal.targetSceneName == LevelSceneName)
            .ToArray();
        Require(matchingPortals.Length == 1,
            $"Expected one hub portal to {LevelSceneName}, found {matchingPortals.Length}.");

        Debug.Log("ORIGINAL LABYRINTH INTEGRATION PASSED: build scene enabled and hub portal connected.");
    }

    private static void AddLevelToBuildSettings()
    {
        if (EditorBuildSettings.scenes.Any(scene => scene.path == LevelScenePath))
        {
            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Select(scene => scene.path == LevelScenePath
                    ? new EditorBuildSettingsScene(scene.path, true)
                    : scene)
                .ToArray();
            return;
        }

        EditorBuildSettings.scenes = EditorBuildSettings.scenes
            .Concat(new[] { new EditorBuildSettingsScene(LevelScenePath, true) })
            .ToArray();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new System.InvalidOperationException(message);
        }
    }
}
#endif
