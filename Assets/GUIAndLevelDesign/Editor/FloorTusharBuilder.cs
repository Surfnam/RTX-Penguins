#if UNITY_EDITOR
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Frozen cave level for Tushar. It starts from the newest teammate scene (player model, camera, menu, UI, lighting),
// then builds a fully enclosed cave out of the same prefabs the other floors use (walkway, rock walls, jump pads).
// Routes: a safe west grotto , a guarded east grotto, and a center chasm
// crossed on jump pads. All three meet in the north cavern, which leads over an ice bridge to the exit.
// Build with RTX Penguins > Build Tushar Cave Floor, check with RTX Penguins > Validate Tushar Cave Floor.
public static class FloorTusharBuilder
{
    private const string ScenePath = "Assets/Scenes/LabyrinthFloorTushar.unity";
    private const string BaseScenePath = "Assets/Scenes/LabyrinthFloorAryan.unity";
    private const string OldScenePath = "Assets/Scenes/FloorIceCave.unity";
    private const string MaterialFolder = "Assets/GUIAndLevelDesign/Materials";

    private const string WalkwayPrefab = "Assets/Prefabs/walkway1.prefab";
    private const string WallPrefab = "Assets/Prefabs/RockWall Stone.prefab";
    private const string PadPrefab04 = "Assets/Prefabs/Jump 04.prefab";
    private const string PadPrefab02 = "Assets/Prefabs/Jump 02.prefab";
    private const string StartPlazaPrefab = "Assets/Prefabs/Start Plaza.prefab";
    private const string ExitPrefab = "Assets/Prefabs/Sealed Exit Goal.prefab";
    private const string CheckpointPrefab = "Assets/Prefabs/Checkpoint.prefab";
    private const string TurretPrefab = "Assets/Prefabs/Turrets/Turret.prefab";
    private const string KindNpcPrefab = "Assets/Prefabs/NPC Stuff/Kind NPC.prefab";
    private const string EnemyNpcPrefab = "Assets/Prefabs/NPC Stuff/Enemy NPC .prefab";
    private const string DialogueUiPrefab = "Assets/Prefabs/NPC Stuff/NPC Dialogue UI.prefab";
    private const string RockPrefabA = "Assets/Prefabs/Mountain/Mountain2.prefab";
    private const string RockPrefabB = "Assets/Prefabs/Mountain/Montain 003 (1).prefab";
    private const string PortraitPrefab = "Assets/Prefabs/NPC Stuff/NPCPortrait.prefab";

    // Same orientations the other levels use for these prefabs.
    private static readonly Quaternion StoneRotation = Quaternion.Euler(-90f, 0f, -89.4f);
    private static readonly Quaternion Pad04Rotation = Quaternion.Euler(0f, 0f, -181f);
    private static readonly Quaternion Pad02Rotation = Quaternion.Euler(0f, 0f, 178.7f);

    private static System.Random rng = new System.Random(7);
    private static float Rand(float min, float max) { return min + (float)rng.NextDouble() * (max - min); }

    private const float FloorY = 0.5f;     // walking surface of every room
    private const float RoomCeiling = 10.5f;
    private const float CavernCeiling = 15.5f;

    private static readonly string[] RemoveByName = { "LABYRINTH_LEVEL_FLOOR_01", "Main Ice Block", "Cube (1)", "Mountains", "NPCs" };
    private static readonly string[] RemoveBySource = { "Checkpoint", "Enemy NPC", "Distant Ice Shelf", "Glacier", "Turret", "Mountain", "Resources/Inventory" };

    [MenuItem("RTX Penguins/Build Tushar Cave Floor")]
    public static void BuildFloor()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(BaseScenePath) == null)
        {
            Debug.LogError($"Missing {BaseScenePath}. Run 'git pull origin main' first.");
            return;
        }

        if (!AssetDatabase.IsValidFolder(MaterialFolder))
        {
            AssetDatabase.CreateFolder("Assets/GUIAndLevelDesign", "Materials");
        }

        rng = new System.Random(7);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AssetDatabase.DeleteAsset(OldScenePath);
        AssetDatabase.DeleteAsset("Assets/Scenes/FloorIceCave");
        AssetDatabase.DeleteAsset(ScenePath);
        AssetDatabase.CopyAsset(BaseScenePath, ScenePath);
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        ClearBaseLevel();

        Material water = GetMaterial("Tushar_Water", new Color(0.1f, 0.45f, 0.75f), 0.9f);
        Material gem = GetMaterial("Tushar_Gem", new Color(1f, 0.58f, 0.06f), 0.7f);

        GameObject root = new GameObject("TUSHAR_CAVE_FLOOR");
        Transform floors = NewGroup("Floors", root.transform);
        Transform shell = NewGroup("Cave_Shell", root.transform);
        Transform hazards = NewGroup("Water_Hazards", root.transform);
        Transform markers = NewGroup("Puzzle_Piece_Placement_Markers", root.transform);
        Transform pickups = NewGroup("Inventory_Pickups", root.transform);
        Transform lights = NewGroup("Cave_Lights", root.transform);

        BuildFloors(floors);
        BuildPads(floors);
        BuildWalls(shell);
        BuildCeilings(shell);

        // Freezing water: the chasm and the pit under the ice bridge.
        WaterHazard("Chasm Water", new Vector3(0f, -5f, 27f), new Vector3(20f, 2f, 18f), water, hazards);
        WaterHazard("Alcove Water", new Vector3(-52f, -5f, 24f), new Vector3(21f, 2f, 15f), water, hazards);
        WaterHazard("Bridge Water", new Vector3(0f, -5f, 72f), new Vector3(16f, 2f, 16f), water, hazards);
        WaterHazard("Deep Water", new Vector3(0f, -9f, 40f), new Vector3(220f, 2f, 220f), water, hazards);

        PuzzleMarker("Piece Marker 01 - West Grotto", new Vector3(-36f, FloorY + 1.7f, 31f), gem, markers);
        PuzzleMarker("Piece Marker 02 - Frozen Alcove", new Vector3(-59f, 3.0f + 1.7f, 24f), gem, markers);
        PuzzleMarker("Piece Marker 03 - East Grotto", new Vector3(36f, FloorY + 1.7f, 31f), gem, markers);
        PuzzleMarker("Piece Marker 04 - Summit Ledge", new Vector3(33f, 7.5f + 1.7f, 57f), gem, markers);

        Material beamMaterial = GetUnlitMaterial("Tushar_Beam", new Color(1f, 0.62f, 0.1f));
        foreach (Transform marker in markers)
        {
            if (marker.name.StartsWith("Piece Marker") && !marker.name.EndsWith("Pedestal")) AddBeacon(marker.position, beamMaterial, lights);
        }

        BuildDecor(shell);
        PlacePickups(pickups);
        BuildLights(lights);
        GameObject player = PlacePlayer();
        PlaceCheckpoints(root.transform);
        BuildExit(root.transform);
        AddCreatures(root.transform, player);
        EnsureDialogueUi(root.transform);
        ApplyAtmosphere();
        BakeNavMesh(floors);

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ScenePath);
        UpdateBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log($"Built Tushar cave floor at {ScenePath}");
    }

    // ---------- scene setup ----------

    private static void ClearBaseLevel()
    {
        foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            bool remove = System.Array.IndexOf(RemoveByName, root.name) >= 0;
            if (!remove)
            {
                GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(root);
                string path = source != null ? AssetDatabase.GetAssetPath(source) : string.Empty;
                foreach (string key in RemoveBySource)
                {
                    if (path.Contains(key)) remove = true;
                }
            }
            if (remove) Object.DestroyImmediate(root);
        }
    }

    private static GameObject PlacePlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawn = new Vector3(0f, FloorY + 1.5f, -30f);
        player.transform.position = spawn;
        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.startPoint = spawn;
            controller.currentCheckpoint = spawn;
        }
        if (player.GetComponent<PlayerPuzzlePiece>() == null) player.AddComponent<PlayerPuzzlePiece>();
        return player;
    }

    private static void ApplyAtmosphere()
    {
        foreach (Light light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Directional)
            {
                light.intensity = 0.3f;
                light.color = new Color(0.55f, 0.72f, 1f);
            }
        }
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.04f, 0.09f, 0.15f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.012f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.24f, 0.34f);
    }

    // ---------- layout ----------

    private static void BuildFloors(Transform parent)
    {
        // Start hall, corridor, central hub.
        Slab("Start Hall", parent, 0f, -30f, 24f, 16f, FloorY, false);
        Slab("Entry Corridor", parent, 0f, -14f, 12f, 16f, FloorY, false);
        Slab("Hub Cavern", parent, 0f, 6f, 40f, 24f, FloorY, false);

        // West: tunnel, grotto, hidden alcove.
        Slab("West Tunnel", parent, -26f, 6f, 12f, 12f, FloorY, false);
        Slab("West Grotto", parent, -30f, 24f, 20f, 24f, FloorY, false);
        // Alcove: a visible archway in the west grotto's far wall, then stepping stones over freezing water to the last piece.
        Slab("Alcove Entry", parent, -41.75f, 24f, 3.5f, 6f, FloorY, false);
        Slab("Alcove Stone 1", parent, -46f, 24f, 2.6f, 2.6f, 1.0f, false);
        Slab("Alcove Stone 2", parent, -49f, 27.5f, 2.6f, 2.6f, 1.5f, false);
        Slab("Alcove Stone 3", parent, -52f, 24.5f, 2.6f, 2.6f, 2.0f, false);
        Slab("Alcove Stone 4", parent, -55f, 27f, 2.6f, 2.6f, 2.5f, false);
        Slab("Alcove Platform", parent, -59f, 24f, 5f, 6f, 3.0f, false);

        // East: tunnel and grotto.
        Slab("East Tunnel", parent, 26f, 6f, 12f, 12f, FloorY, false);
        Slab("East Grotto", parent, 30f, 24f, 20f, 24f, FloorY, false);

        // North cavern, summit ledge, ice bridge, exit hall.
        Slab("North Cavern", parent, 0f, 50f, 80f, 28f, FloorY, false);
        Slab("Summit Ledge", parent, 32.5f, 57f, 12f, 10f, 7.5f, false);
        Slab("Ice Bridge", parent, 0f, 72f, 3f, 16f, FloorY, false);
        Slab("Exit Hall", parent, 0f, 88f, 24f, 16f, FloorY, false);

        Pad(StartPlazaPrefab, Pad04Rotation, "Start Plaza", parent, 0f, -30f, FloorY + 0.05f, 10f);
    }

    private static void BuildPads(Transform parent)
    {
        // Chasm crossing: each pad a little higher, ending at the north cavern.
        Pad(PadPrefab04, Pad04Rotation, "Chasm Pad 1", parent, 0f, 22f, 1.0f, 3.5f);
        Pad(PadPrefab02, Pad02Rotation, "Chasm Pad 2", parent, -3.5f, 26.5f, 1.5f, 3.5f);
        Pad(PadPrefab04, Pad04Rotation, "Chasm Pad 3", parent, 3f, 30.5f, 2.0f, 3.5f);
        Pad(PadPrefab02, Pad02Rotation, "Chasm Pad 4", parent, 0f, 34f, 2.5f, 3.5f);

        // Optional climb to the summit ledge: wide walkway steps, each 1.8 or less above the last.
        Slab("Summit Step 1", parent, 14f, 46f, 5f, 5f, 2.3f, false);
        Slab("Summit Step 2", parent, 19.5f, 49.5f, 5f, 5f, 4.0f, false);
        Slab("Summit Step 3", parent, 24f, 54f, 5f, 5f, 5.7f, false);
    }

    private static void BuildWalls(Transform parent)
    {
        float h = RoomCeiling - FloorY;
        float hc = CavernCeiling - FloorY;

        // Start hall and corridor.
        Wall("Start Hall West", parent, -12f, -38f, -12f, -22f, h);
        Wall("Start Hall East", parent, 12f, -38f, 12f, -22f, h);
        Wall("Start Hall South", parent, -12f, -38f, 12f, -38f, h);
        Wall("Start Hall North W", parent, -12f, -22f, -6f, -22f, h);
        Wall("Start Hall North E", parent, 6f, -22f, 12f, -22f, h);
        Wall("Corridor West", parent, -6f, -22f, -6f, -6f, h);
        Wall("Corridor East", parent, 6f, -22f, 6f, -6f, h);

        // Hub.
        Wall("Hub South W", parent, -20f, -6f, -6f, -6f, h);
        Wall("Hub South E", parent, 6f, -6f, 20f, -6f, h);
        Wall("Hub West Low", parent, -20f, -6f, -20f, 0f, h);
        Wall("Hub East Low", parent, 20f, -6f, 20f, 0f, h);
        Wall("Hub North W", parent, -20f, 18f, -10f, 18f, h);
        Wall("Hub North E", parent, 10f, 18f, 20f, 18f, h);
        Wall("Hub Pillar W", parent, -8f, 6f, -8f, 8f, h);
        Wall("Hub Pillar E", parent, 8f, 6f, 8f, 8f, h);

        // Chasm side walls.
        Wall("Chasm West", parent, -10f, 18f, -10f, 36f, h);
        Wall("Chasm East", parent, 10f, 18f, 10f, 36f, h);

        // West tunnel and grotto. The open archway at z 22..26 in the far wall leads to the alcove.
        Wall("West Tunnel South", parent, -32f, 0f, -20f, 0f, h);
        Wall("West Tunnel West", parent, -32f, 0f, -32f, 12f, h);
        Wall("West Grotto East", parent, -20f, 12f, -20f, 36f, h);
        Wall("West Grotto Far A", parent, -40f, 12f, -40f, 22f, h);
        Wall("West Grotto Far B", parent, -40f, 26f, -40f, 36f, h);
        Wall("Alcove North", parent, -62f, 32f, -40f, 32f, h);
        Wall("Alcove South", parent, -62f, 16f, -40f, 16f, h);
        Wall("Alcove West", parent, -62f, 16f, -62f, 32f, h);
        Wall("Alcove Far A", parent, -40f, 16f, -40f, 18f, h);
        Wall("Alcove Far B", parent, -40f, 30f, -40f, 32f, h);

        // East tunnel and grotto.
        Wall("East Tunnel South", parent, 20f, 0f, 32f, 0f, h);
        Wall("East Tunnel East", parent, 32f, 0f, 32f, 12f, h);
        Wall("East Grotto West", parent, 20f, 12f, 20f, 36f, h);
        Wall("East Grotto Far", parent, 40f, 12f, 40f, 36f, h);

        // Cavern.
        Wall("Cavern South W", parent, -20f, 36f, -10f, 36f, hc);
        Wall("Cavern South E", parent, 10f, 36f, 20f, 36f, hc);
        Wall("Cavern West", parent, -40f, 36f, -40f, 64f, hc);
        Wall("Cavern East", parent, 40f, 36f, 40f, 64f, hc);
        Wall("Cavern North W", parent, -40f, 64f, -8f, 64f, hc);
        Wall("Cavern North E", parent, 8f, 64f, 40f, 64f, hc);

        // Ice bridge hall and exit.
        Wall("Bridge West", parent, -8f, 64f, -8f, 80f, h);
        Wall("Bridge East", parent, 8f, 64f, 8f, 80f, h);
        Wall("Exit Hall South W", parent, -12f, 80f, -8f, 80f, h);
        Wall("Exit Hall South E", parent, 8f, 80f, 12f, 80f, h);
        Wall("Exit Hall West", parent, -12f, 80f, -12f, 96f, h);
        Wall("Exit Hall East", parent, 12f, 80f, 12f, 96f, h);
        Wall("Exit Hall North", parent, -12f, 96f, 12f, 96f, h);
    }

    private static void BuildCeilings(Transform parent)
    {
        Slab("Ceiling Start Hall", parent, 0f, -30f, 28f, 20f, RoomCeiling, true);
        Slab("Ceiling Corridor", parent, 0f, -14f, 16f, 16f, RoomCeiling, true);
        Slab("Ceiling Hub", parent, 0f, 6f, 44f, 28f, RoomCeiling, true);
        Slab("Ceiling West Tunnel", parent, -26f, 6f, 16f, 16f, RoomCeiling, true);
        Slab("Ceiling West Grotto", parent, -30f, 24f, 24f, 28f, RoomCeiling, true);
        Slab("Ceiling Alcove", parent, -51f, 24f, 26f, 20f, RoomCeiling, true);
        Slab("Ceiling East Tunnel", parent, 26f, 6f, 16f, 16f, RoomCeiling, true);
        Slab("Ceiling East Grotto", parent, 30f, 24f, 24f, 28f, RoomCeiling, true);
        Slab("Ceiling Chasm", parent, 0f, 27f, 24f, 22f, RoomCeiling, true);
        Slab("Ceiling Cavern", parent, 0f, 50f, 84f, 32f, CavernCeiling, true);
        Slab("Ceiling Bridge", parent, 0f, 72f, 20f, 20f, RoomCeiling, true);
        Slab("Ceiling Exit Hall", parent, 0f, 88f, 28f, 20f, RoomCeiling, true);
    }

    private static void BuildLights(Transform parent)
    {
        Color ice = new Color(0.55f, 0.85f, 1f);
        Color warm = new Color(1f, 0.75f, 0.45f);
        AddCaveLight(new Vector3(0f, 7f, -30f), ice, 22f, 4f, parent);
        AddCaveLight(new Vector3(0f, 7f, 6f), ice, 30f, 5f, parent);
        AddCaveLight(new Vector3(-28f, 6f, 20f), ice, 24f, 4f, parent);
        AddCaveLight(new Vector3(-52f, 7f, 24f), warm, 22f, 5f, parent);
        AddCaveLight(new Vector3(28f, 6f, 20f), ice, 24f, 4f, parent);
        AddCaveLight(new Vector3(0f, 9f, 27f), ice, 22f, 5f, parent);
        AddCaveLight(new Vector3(-20f, 9f, 50f), ice, 30f, 5f, parent);
        AddCaveLight(new Vector3(20f, 9f, 50f), ice, 30f, 5f, parent);
        AddCaveLight(new Vector3(33f, 12f, 57f), warm, 16f, 5f, parent);
        AddCaveLight(new Vector3(18f, 8f, 48f), warm, 14f, 4f, parent);
        // Warm glow marks the alcove archway.
        AddCaveLight(new Vector3(-39f, 4f, 24f), warm, 10f, 5f, parent);
        AddCaveLight(new Vector3(0f, 6f, 72f), ice, 20f, 4f, parent);
        AddCaveLight(new Vector3(0f, 7f, 90f), new Color(0.3f, 1f, 0.55f), 24f, 6f, parent);
    }

    private static void PlacePickups(Transform parent)
    {
        (string prefab, Vector3 position)[] pickups =
        {
            ("JumpPotionPickup", new Vector3(3f, FloorY + 1.2f, -30f)),
            ("CoinPickup", new Vector3(0f, FloorY + 1.2f, -14f)),
            ("CoinPickup", new Vector3(0f, FloorY + 1.2f, -8f)),
            ("HealthPotionPickup", new Vector3(14f, FloorY + 1.2f, 12f)),
            ("CoinPickup", new Vector3(-14f, FloorY + 1.2f, 6f)),
            ("CoinPickup", new Vector3(-26f, FloorY + 1.2f, 6f)),
            ("CoinPickup", new Vector3(-30f, FloorY + 1.2f, 20f)),
            ("CoinPickup", new Vector3(-26f, FloorY + 1.2f, 30f)),
            ("CoinPickup", new Vector3(-46f, 1.0f + 1.2f, 24f)),
            ("CoinPickup", new Vector3(-49f, 1.5f + 1.2f, 27.5f)),
            ("CoinPickup", new Vector3(-52f, 2.0f + 1.2f, 24.5f)),
            ("CoinPickup", new Vector3(-55f, 2.5f + 1.2f, 27f)),
            ("MaxHeartPickup", new Vector3(-60.5f, 3.0f + 1.2f, 26.5f)),
            ("InvisPotionPickup", new Vector3(-60.5f, 3.0f + 1.2f, 21.5f)),
            ("CoinPickup", new Vector3(14f, FloorY + 1.2f, 6f)),
            ("CoinPickup", new Vector3(30f, FloorY + 1.2f, 22f)),
            ("CoinPickup", new Vector3(0f, 1f + 1.2f, 22f)),
            ("CoinPickup", new Vector3(-3.5f, 1.5f + 1.2f, 26.5f)),
            ("CoinPickup", new Vector3(3f, 2f + 1.2f, 30.5f)),
            ("CoinPickup", new Vector3(-12f, FloorY + 1.2f, 44f)),
            ("CoinPickup", new Vector3(14f, 2.3f + 1.2f, 46f)),
            ("CoinPickup", new Vector3(19.5f, 4.0f + 1.2f, 49.5f)),
            ("CoinPickup", new Vector3(24f, 5.7f + 1.2f, 54f)),
            ("JumpPotionPickup", new Vector3(-6f, FloorY + 1.2f, 56f)),
            ("CoinPickup", new Vector3(0f, FloorY + 1.2f, 70f)),
            ("CoinPickup", new Vector3(0f, FloorY + 1.2f, 76f)),
        };

        foreach ((string prefab, Vector3 position) in pickups)
        {
            GameObject asset = Resources.Load<GameObject>($"Inventory/{prefab}");
            if (asset == null)
            {
                Debug.LogWarning($"Missing pickup prefab {prefab}");
                continue;
            }
            GameObject pickup = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            pickup.transform.SetParent(parent);
            pickup.transform.position = position;
        }
    }

    private static void PlaceCheckpoints(Transform parent)
    {
        Spawn(CheckpointPrefab, new Vector3(0f, FloorY + 0.1f, 2f), parent);
        Spawn(CheckpointPrefab, new Vector3(0f, FloorY + 0.1f, 42f), parent);
        Spawn(CheckpointPrefab, new Vector3(0f, FloorY + 0.1f, 60f), parent);
    }

    private static void BuildExit(Transform parent)
    {
        Vector3 portalCenter = new Vector3(0f, FloorY + 1.9f, 92f);
        GameObject exit = Spawn(ExitPrefab, Vector3.zero, parent);
        if (exit == null) return;

        Transform portal = exit.transform.Find("Exit Portal - Win UI Hook");
        if (portal == null)
        {
            foreach (Transform child in exit.GetComponentsInChildren<Transform>())
            {
                if (child.name.Contains("Win UI Hook")) portal = child;
            }
        }
        if (portal == null)
        {
            Debug.LogWarning("Exit prefab has no win portal child.");
            return;
        }

        exit.transform.position += portalCenter - portal.position;

        // The prefab's portal only has a trigger; MenuStateTrigger needs a solid gate collider too (same sizes as Floor 01).
        BoxCollider trigger = portal.GetComponent<BoxCollider>();
        if (trigger != null)
        {
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.5f, 1.5f, 3.5f);
            bool hasGate = false;
            foreach (Collider col in portal.GetComponents<Collider>())
            {
                if (!col.isTrigger) hasGate = true;
            }
            if (!hasGate) portal.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.8f, 0.8f, 0.8f);
        }
    }

    private static void AddCreatures(Transform parent, GameObject player)
    {
        Transform npcs = NewGroup("Creatures", parent);

        ConfigureNpc(Spawn(KindNpcPrefab, new Vector3(-30f, FloorY + 0.1f, 18f), npcs), player, 5, 1);
        ConfigureNpc(Spawn(KindNpcPrefab, new Vector3(-22f, FloorY + 0.1f, 48f), npcs), player, 6, 2);

        PlaceEnemy(new Vector3(30f, FloorY + 0.1f, 24f), new Vector3(14f, 2f, 14f), player, npcs);
        PlaceEnemy(new Vector3(12f, FloorY + 0.1f, 52f), new Vector3(16f, 2f, 12f), player, npcs);

        // Turrets: east tunnel entrance, cavern edge covering the chasm pads, cavern edge covering the ice bridge.
        PlaceTurret(new Vector3(24f, FloorY, 1.8f), 12f, player, parent);
        PlaceTurret(new Vector3(8.5f, FloorY, 37.5f), 18f, player, parent);
        PlaceTurret(new Vector3(-7f, FloorY, 62.5f), 16f, player, parent);
    }

    private static void PlaceEnemy(Vector3 position, Vector3 area, GameObject player, Transform parent)
    {
        GameObject enemy = Spawn(EnemyNpcPrefab, position, parent);
        if (enemy == null) return;
        EnemyNPC brain = enemy.GetComponentInChildren<EnemyNPC>();
        if (brain == null) return;
        brain.player = player;
        brain.areaCenter = position;
        brain.areaSize = area;
        EditorUtility.SetDirty(brain);
    }

    private static void PlaceTurret(Vector3 position, float range, GameObject player, Transform parent)
    {
        GameObject turret = Spawn(TurretPrefab, position, parent);
        if (turret == null) return;
        Turret component = turret.GetComponentInChildren<Turret>();
        if (component != null)
        {
            component.player = player;
            component.maxDistance = range;
            component.secondsBetweenShots = 1.2f;
            component.ballSpeed = 12f;
            EditorUtility.SetDirty(component);
        }
    }

    private static void ConfigureNpc(GameObject npc, GameObject player, int dialogue, int coins)
    {
        if (npc == null) return;
        LoreNPC lore = npc.GetComponentInChildren<LoreNPC>();
        if (lore == null) return;
        lore.player = player;
        lore.areaCenter = npc.transform.position;
        lore.areaSize = new Vector3(6f, 2f, 6f);
        lore.dialogueNumber = dialogue;
        lore.coinAmount = coins;
        EditorUtility.SetDirty(lore);
    }

    private static void EnsureDialogueUi(Transform parent)
    {
        if (Object.FindFirstObjectByType<NPCDialogueUI>() == null)
        {
            Spawn(DialogueUiPrefab, Vector3.zero, parent);
            Spawn(PortraitPrefab, new Vector3(-29.26f, 2.66f, -106.8f), parent);
        }
    }

    private static void BakeNavMesh(Transform floors)
    {
        NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
        if (surface == null)
        {
            Debug.LogWarning("No NavMeshSurface in the base scene; NPCs will not path.");
            return;
        }

        // Bake only the walkable floors so walls, ceilings and water are not walkable for enemies.
        surface.transform.position = Vector3.zero;
        floors.SetParent(surface.transform, true);
        surface.RemoveData();
        surface.navMeshData = null;
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();
    }

    // ---------- validation ----------

    [MenuItem("RTX Penguins/Validate Tushar Cave Floor")]
    public static void ValidateFloor()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Require(Object.FindObjectsByType<PuzzlePieceDisplay>(FindObjectsSortMode.None).Length == 4, "Expected 4 puzzle placement markers.");

        int wins = 0;
        foreach (MenuStateTrigger trigger in Object.FindObjectsByType<MenuStateTrigger>(FindObjectsSortMode.None))
        {
            if (trigger.TriggerResult == MenuStateTrigger.Result.Win)
            {
                wins++;
                Require(trigger.requiredPieces == 4, "Win trigger must require 4 pieces.");
                bool hasSolidGate = false;
                foreach (Collider col in trigger.GetComponents<Collider>())
                {
                    if (!col.isTrigger) hasSolidGate = true;
                }
                Require(hasSolidGate, "Win portal needs a solid gate collider.");
            }
        }
        Require(wins == 1, $"Expected 1 win trigger, found {wins}.");

        Require(Object.FindObjectsByType<Hazard>(FindObjectsSortMode.None).Length >= 2, "Expected at least 2 water hazards.");
        Require(Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).Length >= 3, "Expected at least 3 checkpoints.");
        Require(Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length == 1, "Expected exactly 1 player.");
        Require(Object.FindObjectsByType<PenguinMenuController>(FindObjectsSortMode.None).Length == 1, "Expected exactly 1 menu controller.");

        ThirdPersonCamera camera = Object.FindFirstObjectByType<ThirdPersonCamera>();
        Require(camera != null && camera.player != null, "Camera is not connected to the player.");

        Require(Object.FindObjectsByType<Turret>(FindObjectsSortMode.None).Length >= 2, "Expected at least 2 turrets.");
        foreach (Turret turret in Object.FindObjectsByType<Turret>(FindObjectsSortMode.None))
        {
            Require(turret.player != null && turret.ballPrefab != null, "A turret is missing its player or ball prefab.");
        }

        Require(Object.FindObjectsByType<LoreNPC>(FindObjectsSortMode.None).Length >= 2, "Expected at least 2 lore NPCs.");
        Require(Object.FindObjectsByType<EnemyNPC>(FindObjectsSortMode.None).Length >= 2, "Expected at least 2 enemy NPCs.");
        Require(Object.FindFirstObjectByType<NPCDialogueUI>() != null, "Missing NPC Dialogue UI.");

        NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
        Require(surface != null && surface.navMeshData != null, "NavMesh is not baked.");

        Debug.Log("TUSHAR CAVE FLOOR VALIDATION PASSED");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new System.InvalidOperationException(message);
        }
    }

    // ---------- prefab and primitive helpers ----------

    private static GameObject Instance(string path, Transform parent)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null)
        {
            Debug.LogWarning($"Missing prefab {path}");
            return null;
        }
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        instance.transform.SetParent(parent, false);
        return instance;
    }

    private static GameObject Spawn(string path, Vector3 position, Transform parent)
    {
        GameObject instance = Instance(path, parent);
        if (instance != null) instance.transform.position = position;
        return instance;
    }

    private static Bounds RenderBounds(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    // Moves go so its bounds are centered on (cx, cz) horizontally and its top (or bottom) sits at y.
    private static void AlignBounds(GameObject go, float cx, float cz, float y, bool alignTop)
    {
        Bounds b = RenderBounds(go);
        float currentY = alignTop ? b.max.y : b.min.y;
        go.transform.position += new Vector3(cx - b.center.x, y - currentY, cz - b.center.z);
    }

    // Scales each local axis of go so its world-space bounds match target (x, y, z). Works for any axis-aligned rotation.
    private static void FitAxes(GameObject go, Vector3 target)
    {
        Bounds b = RenderBounds(go);
        Quaternion rotation = go.transform.rotation;
        Vector3 scale = go.transform.localScale;
        for (int i = 0; i < 3; i++)
        {
            Vector3 unit = Vector3.zero;
            unit[i] = 1f;
            Vector3 world = rotation * unit;
            int axis = 0;
            if (Mathf.Abs(world.y) > Mathf.Abs(world[axis])) axis = 1;
            if (Mathf.Abs(world.z) > Mathf.Abs(world[axis])) axis = 2;
            if (b.size[axis] > 0.0001f) scale[i] *= target[axis] / b.size[axis];
        }
        go.transform.localScale = scale;
    }

    // A walkway tile stretched to cover a rectangle (1 unit thick); flip=true turns it over to make a ceiling.
    private static GameObject Slab(string name, Transform parent, float cx, float cz, float sx, float sz, float topY, bool flip)
    {
        GameObject go = Instance(WalkwayPrefab, parent);
        if (go == null) return null;
        go.name = name;
        go.transform.rotation = flip ? Quaternion.Euler(180f, 0f, 0f) : Quaternion.identity;
        FitAxes(go, new Vector3(sx, 1f, sz));
        AlignBounds(go, cx, cz, topY, true);
        return go;
    }

    private static GameObject Pad(string path, Quaternion rotation, string name, Transform parent, float cx, float cz, float topY, float footprint)
    {
        GameObject go = Instance(path, parent);
        if (go == null) return null;
        go.name = name;
        go.transform.rotation = rotation;
        Bounds b = RenderBounds(go);
        go.transform.localScale *= footprint / Mathf.Max(b.size.x, b.size.z);
        AlignBounds(go, cx, cz, topY, true);
        return go;
    }

    // A straight wall from (x1,z1) to (x2,z2): rock-stone pieces tiled along the line and fitted to the wall size.
    // The visible pieces have no colliders; one invisible box per wall does the blocking so the size is predictable.
    private const float WallThickness = 2f;
    private const float WallPieceLength = 8f;

    private static void Wall(string name, Transform parent, float x1, float z1, float x2, float z2, float height, bool solid = true)
    {
        Vector3 from = new Vector3(x1, 0f, z1);
        Vector3 dir = new Vector3(x2 - x1, 0f, z2 - z1);
        float length = dir.magnitude;
        if (length < 0.01f) return;
        dir /= length;

        int count = Mathf.Max(1, Mathf.CeilToInt(length / WallPieceLength));
        float pieceLength = length / count * 1.08f;
        bool runsAlongX = Mathf.Abs(dir.x) > Mathf.Abs(dir.z);
        Transform group = NewGroup(name, parent);

        for (int i = 0; i < count; i++)
        {
            GameObject piece = Instance(WallPrefab, group);
            if (piece == null) return;
            piece.name = $"{name} {i + 1}";
            piece.transform.rotation = StoneRotation;

            // Turn the piece so its long side follows the wall, then fit it to run x thickness x height.
            Bounds natural = RenderBounds(piece);
            bool pieceRunsAlongX = natural.size.x >= natural.size.z;
            Vector3 pieceAxis = pieceRunsAlongX ? Vector3.right : Vector3.forward;
            float yaw = Vector3.SignedAngle(pieceAxis, dir, Vector3.up);
            piece.transform.rotation = Quaternion.AngleAxis(yaw, Vector3.up) * StoneRotation;
            Vector3 target = new Vector3(
                runsAlongX ? pieceLength : WallThickness,
                height,
                runsAlongX ? WallThickness : pieceLength);
            FitAxes(piece, target);

            Vector3 center = from + dir * (length * (i + 0.5f) / count);
            AlignBounds(piece, center.x, center.z, FloorY, false);
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>())
            {
                Object.DestroyImmediate(collider);
            }
        }

        // Lumpy rock bulging out of the wall face so it doesn't read as a flat panel (visual only).
        int bumps = solid ? Mathf.RoundToInt(length / 4f) : 0;
        Vector3 normal = new Vector3(-dir.z, 0f, dir.x);
        for (int i = 0; i < bumps; i++)
        {
            GameObject bump = Instance(WallPrefab, group);
            if (bump == null) break;
            bump.name = $"{name} Bump {i + 1}";
            float along = Rand(0.5f, length - 0.5f);
            float bumpHeight = Rand(height * 0.25f, height * 0.7f);
            float bumpWidth = Rand(2.5f, 5f);
            bump.transform.rotation = Quaternion.Euler(Rand(-12f, 12f), Rand(0f, 360f), Rand(-12f, 12f)) * StoneRotation;
            FitAxes(bump, new Vector3(bumpWidth, bumpHeight, bumpWidth));
            Vector3 at = from + dir * along + normal * Rand(-1.3f, 1.3f);
            float baseY = Rand(0f, height - bumpHeight);
            AlignBounds(bump, at.x, at.z, FloorY + baseY, false);
            StripColliders(bump);
        }

        if (solid)
        {
            GameObject blocker = new GameObject($"{name} Collider");
            blocker.transform.SetParent(group, false);
            Vector3 mid = from + dir * (length * 0.5f);
            blocker.transform.position = new Vector3(mid.x, FloorY + height * 0.5f, mid.z);
            BoxCollider box = blocker.AddComponent<BoxCollider>();
            box.size = runsAlongX ? new Vector3(length, height, WallThickness) : new Vector3(WallThickness, height, length);
        }
    }

    private static void StripColliders(GameObject go)
    {
        foreach (Collider collider in go.GetComponentsInChildren<Collider>())
        {
            Object.DestroyImmediate(collider);
        }
    }

    // A rock formation fitted to width x length. Hanging ones are stalactites (top fixed), standing ones stalagmites.
    private static void Rock(Transform parent, Vector3 position, bool hanging, float width, float length)
    {
        string path = rng.Next(2) == 0 ? RockPrefabA : RockPrefabB;
        GameObject go = Instance(path, parent);
        if (go == null) return;
        go.name = hanging ? "Stalactite" : "Stalagmite";
        go.transform.rotation = Quaternion.Euler(hanging ? 180f : 0f, Rand(0f, 360f), 0f);
        FitAxes(go, new Vector3(width, length, width));
        AlignBounds(go, position.x, position.z, position.y, hanging);
        StripColliders(go);
    }

    private static void BuildDecor(Transform parent)
    {
        Transform decor = NewGroup("Cave_Decor", parent);
        // cx, cz, sx, sz, ceiling top
        (float cx, float cz, float sx, float sz, float ceiling)[] rooms =
        {
            (0f, -30f, 24f, 16f, RoomCeiling), (0f, -14f, 12f, 16f, RoomCeiling), (0f, 6f, 40f, 24f, RoomCeiling),
            (-26f, 6f, 12f, 12f, RoomCeiling), (-30f, 24f, 20f, 24f, RoomCeiling), (-51f, 24f, 22f, 16f, RoomCeiling),
            (26f, 6f, 12f, 12f, RoomCeiling), (30f, 24f, 20f, 24f, RoomCeiling), (0f, 50f, 80f, 28f, CavernCeiling),
            (0f, 72f, 16f, 16f, RoomCeiling), (0f, 88f, 24f, 16f, RoomCeiling),
        };

        foreach ((float cx, float cz, float sx, float sz, float ceiling) room in rooms)
        {
            bool cavern = room.ceiling > RoomCeiling;
            int hanging = Mathf.Max(3, Mathf.RoundToInt(room.sx * room.sz / 35f));
            for (int i = 0; i < hanging; i++)
            {
                Vector3 at = new Vector3(
                    room.cx + Rand(-room.sx / 2f + 1f, room.sx / 2f - 1f),
                    room.ceiling - 0.8f,
                    room.cz + Rand(-room.sz / 2f + 1f, room.sz / 2f - 1f));
                Rock(decor, at, true, Rand(1.2f, 3.2f), Rand(2f, cavern ? 8f : 5f));
            }

            int standing = Mathf.Max(3, Mathf.RoundToInt((room.sx + room.sz) / 5f));
            for (int i = 0; i < standing; i++)
            {
                // Hug the walls so the walking lanes stay clear.
                bool alongX = rng.Next(2) == 0;
                float side = rng.Next(2) == 0 ? -1f : 1f;
                float inset = Rand(1.2f, 2.8f);
                float x = alongX ? room.cx + Rand(-room.sx / 2f + 1f, room.sx / 2f - 1f) : room.cx + side * (room.sx / 2f - inset);
                float z = alongX ? room.cz + side * (room.sz / 2f - inset) : room.cz + Rand(-room.sz / 2f + 1f, room.sz / 2f - 1f);
                Rock(decor, new Vector3(x, FloorY - 0.1f, z), false, Rand(1.2f, 2.8f), Rand(1.2f, 3.8f));
            }
        }
    }

    private static void AddBeacon(Vector3 position, Material material, Transform parent)
    {
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "Puzzle Piece Beacon";
        beam.transform.SetParent(parent);
        beam.transform.position = position + Vector3.up * 3.5f;
        beam.transform.localScale = new Vector3(0.18f, 3.5f, 0.18f);
        beam.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(beam.GetComponent<Collider>());
        AddCaveLight(position + Vector3.up * 1.5f, new Color(1f, 0.65f, 0.15f), 14f, 6f, parent);
    }

    private static Material GetUnlitMaterial(string name, Color color)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        Material material = new Material(shader) { name = name, color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void WaterHazard(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cube);
        water.name = name;
        water.transform.SetParent(parent);
        water.transform.position = position;
        water.transform.localScale = scale;
        water.GetComponent<Renderer>().sharedMaterial = material;
        water.GetComponent<BoxCollider>().isTrigger = true;
        water.AddComponent<Hazard>();
    }

    private static void PuzzleMarker(string name, Vector3 position, Material material, Transform parent)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = name;
        marker.transform.SetParent(parent);
        marker.transform.position = position;
        marker.transform.localScale = new Vector3(0.75f, 0.75f, 0.18f);
        marker.transform.rotation = Quaternion.Euler(35f, 45f, 20f);
        marker.GetComponent<Renderer>().sharedMaterial = material;
        BoxCollider trigger = marker.GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.5f, 1.5f, 5f);
        marker.AddComponent<PuzzlePieceDisplay>();
        marker.AddComponent<PuzzlePiece>();

        GameObject pedestal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pedestal.name = $"{name} Pedestal";
        pedestal.transform.SetParent(parent);
        pedestal.transform.position = position - Vector3.up * 1.05f;
        pedestal.transform.localScale = new Vector3(1.4f, 0.15f, 1.4f);
        pedestal.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(pedestal.GetComponent<Collider>());
    }

    private static void AddCaveLight(Vector3 position, Color color, float range, float intensity, Transform parent)
    {
        GameObject go = new GameObject("Cave Light");
        go.transform.SetParent(parent);
        go.transform.position = position;
        Light light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
    }

    private static Transform NewGroup(string name, Transform parent)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        return group.transform;
    }

    private static Material GetMaterial(string name, Color color, float smoothness)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            return existing;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material material = new Material(shader) { name = name, color = color };
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void UpdateBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        bool found = false;
        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            if (existing.path == OldScenePath) continue;
            if (existing.path == ScenePath) found = true;
            scenes.Add(existing);
        }
        if (!found) scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
#endif
