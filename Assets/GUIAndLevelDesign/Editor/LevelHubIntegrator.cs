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
            existing = portal;
        }

        GameObject hubPortalRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(existing.gameObject);
        if (hubPortalRoot == null)
        {
            hubPortalRoot = existing.transform.root.gameObject;
        }

        LoreNPC elder = Object.FindObjectsByType<LoreNPC>(FindObjectsSortMode.None)
            .FirstOrDefault(npc => npc.isVillageElder);
        Require(elder != null, "Could not find the village elder in the hub.");
        elder.anishPortal = hubPortalRoot;
        EditorUtility.SetDirty(elder);

        EditorSceneManager.MarkSceneDirty(hub);
        EditorSceneManager.SaveScene(hub);

        IntegrateLevelExit();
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

        GameObject hubPortalRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(matchingPortals[0].gameObject);
        if (hubPortalRoot == null)
        {
            hubPortalRoot = matchingPortals[0].transform.root.gameObject;
        }

        LoreNPC elder = Object.FindObjectsByType<LoreNPC>(FindObjectsSortMode.None)
            .FirstOrDefault(npc => npc.isVillageElder);
        Require(elder != null && elder.anishPortal == hubPortalRoot,
            "The village elder is not connected to the Original Labyrinth portal.");

        Scene level = EditorSceneManager.OpenScene(LevelScenePath, OpenSceneMode.Single);
        LevelPortal[] exits = Object.FindObjectsByType<LevelPortal>(FindObjectsSortMode.None)
            .Where(portal => portal.targetSceneName == "IntroTutorial")
            .ToArray();
        Require(exits.Length == 1, $"Expected one labyrinth return portal, found {exits.Length}.");
        Require(exits[0].levelCompletedIndex == 4 && exits[0].requiredPieces == 4,
            "The labyrinth return portal has incorrect progression settings.");

        Debug.Log("ORIGINAL LABYRINTH INTEGRATION PASSED: stage-7 hub portal and stage-8 return portal connected.");
    }

    private static void IntegrateLevelExit()
    {
        Scene level = EditorSceneManager.OpenScene(LevelScenePath, OpenSceneMode.Single);
        LevelPortal exit = Object.FindObjectsByType<LevelPortal>(FindObjectsSortMode.None)
            .FirstOrDefault(portal => portal.targetSceneName == "IntroTutorial");

        if (exit == null)
        {
            MenuStateTrigger oldExit = Object.FindObjectsByType<MenuStateTrigger>(FindObjectsSortMode.None)
                .FirstOrDefault(trigger => trigger.TriggerResult == MenuStateTrigger.Result.Win);
            Require(oldExit != null, "Could not find the labyrinth's old win trigger.");

            GameObject exitObject = oldExit.gameObject;
            Object.DestroyImmediate(oldExit);
            exit = exitObject.AddComponent<LevelPortal>();
        }

        exit.gameObject.name = "Exit Portal - Return To Hub";
        exit.targetSceneName = "IntroTutorial";
        exit.levelCompletedIndex = 4;
        exit.requiredPieces = 4;
        EditorUtility.SetDirty(exit);

        EditorSceneManager.MarkSceneDirty(level);
        EditorSceneManager.SaveScene(level);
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
