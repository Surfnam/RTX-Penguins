RTX PENGUINS - Broken Glacier
CS 6457 Video Game Design, Georgia Tech, Fall 2026
Team: RTX Penguins
Game: 3D Platformer Game
Unity version: 6000.0.82f1 (Universal Render Pipeline)

Team members:
  Zoe Ai Skylar Robertson
  Sarvagnya Vijay
  Aryan Roy
  Tushar Cora Suresh
  Dhruv Hinanshu Patel
  Anish Reddy

-------------------------------------------------------------------------------
1. STARTING SCENE
-------------------------------------------------------------------------------
Open and play:  Assets/Scenes/IntroTutorial.unity
It is the first scene in Build Settings and the game's hub: the tutorial, the village
elder's dialogue, and the doors to every floor. Floors unlock in story order
(tracked in Assets/Scripts/LevelMechanics/GameProgression.cs).

Floors (each can also be opened and played on its own for testing):
  LabyrinthFloorZoe-textured, LabyrinthFloorTushar (ice cave), LabyrinthFloorAryan,
  LabyrinthFloorSarv, LabyrinthFloor01 (Anish), Labyrinth Floor Dhruv

-------------------------------------------------------------------------------
2. HOW TO PLAY
-------------------------------------------------------------------------------
You are a penguin climbing through a series of ice floors. On each floor, find the
puzzle pieces, avoid hazards and enemies, and carry the pieces to the exit door.
The door changes colour once you have collected enough pieces.

Controls:
  W A S D / arrow keys   Move
  Mouse                  Move the camera
  Space                  Jump (double jump and glide once unlocked)
  Left Shift             Dash (once unlocked)
  E                      Talk to NPCs and pick up items
  Q                      Use the selected inventory item
  1 - 5                  Select an inventory slot
  Esc                    Pause menu

What to do on each floor:
  - Collect the required puzzle pieces (4 on most floors) and enter the exit door.
  - Water, lava and falling off the level cost a heart and return you to your last checkpoint. Enemy penguins and turrets also damage you. Losing all hearts shows the lose screen.
  - Talk to friendly penguins (E). Your dialogue choices can earn rewards such as coins or potions.
  - Coins, potions (jump boost, health, invisibility), max-heart upgrades and snowballs can be picked up. Invisibility makes enemies and turrets lose you.
  - Dash, double jump and glide are unlocked as you progress through the story.

Where to observe each technology requirement:
  Player movement, animation, footsteps ........ any floor
  Third-person camera with mouse control ....... any floor
  Audio: sound effects plus music that reacts to the game (explore music, danger music when enemies or turrets are close, menu music, win and lose stingers) ... any floor
  Inventory, pickups, consumables, unlockable abilities ....... any floor / hub
  NPC dialogue with choices and rewards ......... hub, Zoe's floor, Tushar's floor
  Enemy NPCs (patrol, chase, attack) on a NavMesh, turrets ... Zoe's, Aryan's, Tushar's floors
  Checkpoints, hazards, disappearing platforms .. Dhruv's floor and all floors
  Menus (start, pause, settings, win, lose) ..... any floor
  Story progression and level hub ............... IntroTutorial

Floor notes:
  LabyrinthFloorTushar (ice cave): a fully enclosed cave with three routes that meet in a north cavern. West route: a friendly penguin, puzzle piece 1, and a frozen alcove
  reached by stepping stones over freezing water (puzzle piece 2). East route: a turret-guarded tunnel and a patrolling enemy (puzzle piece 3). Centre route: a chasm
  crossed on jump pads. An optional climb to a summit ledge holds puzzle piece 4. An ice bridge past a turret leads to the exit.

-------------------------------------------------------------------------------
3. KNOWN PROBLEM AREAS
-------------------------------------------------------------------------------
Reported during testing; please re-check before submitting and delete anything fixed.
  - IntroTutorial.unity: some objects may show a missing prefab (a "Rock Wall 2" prefab
    that was not committed) and a stale Portal Appearance script reference on the
    FrozenSummitPortal object. The exit door and a coin pickup were also reported
    missing at one point (fixed on the hub branch).
  - LabyrinthFloorZoe-textured: the penguin can appear to float on the left side of the
    checkpoint, and the exit was reported to be walk-through before all pieces are
    collected (both were being fixed).
  - Turrets and enemy NPCs rely on a baked NavMesh and shared prefabs. If enemies do not
    move, clear and re-bake the NavMesh Surface on that scene. If turrets only track the
    player and do not fire, check the Turret prefab's references and the line of sight.
  - LabyrinthFloorTushar: the camera can clip into walls in narrow parts of the cave.
  - Some scene or text may still use the word "labyrinth" (scene names and some UI
    text); the game itself is set on ice floors.

-------------------------------------------------------------------------------
4. MANIFEST - WHO IMPLEMENTED WHAT
-------------------------------------------------------------------------------
Tushar Cora Suresh - audio, inventory, and ice cave floor
  Audio system and content:
    Assets/Scripts/Audio/AudioManager.cs
    Assets/Scripts/Audio/MusicStateResolver.cs
    Assets/Scripts/Audio/Editor/AudioSelfCheck.cs
    Assets/Resources/Audio/SFX/ (sound effects, selected and trimmed)
    Assets/Resources/Audio/Music/explore.ogg, danger.ogg
    Assets/Resources/Audio/CREDITS.md
    Audio hooks added in: PlayerController, Pickup, Inventory, Checkpoint, PuzzlePiece, Turret, EnemyNPC, LoreNPC, PenguinMenuController
  Level:
    Assets/Scenes/LabyrinthFloorTushar.unity
    Assets/GUIAndLevelDesign/Materials/Tushar_Water.mat, Tushar_Gem.mat, Tushar_Beam.mat
    Assets/GUIAndLevelDesign/Editor/FloorTusharBuilder.cs (editor generator for the floor)
  Inventory:
    Assets/Scripts/Inventory/Inventory.cs, InventoryHUD.cs, Pickup.cs, JumpBoost.cs
    Assets/Scripts/Inventory/Editor/InventorySelfCheck.cs
    Assets/Prefabs/Inventory/CoinPickup.prefab, ItemPickup.prefab, JumpPotionPickup.prefab
    Assets/Scenes/Inventory_testScene.unity
  Also: this readme.

Zoe Ai Skylar Robertson - NPCs, enemies, turrets, tutorial, credits
    Assets/Scenes/LabyrinthFloorZoe-textured.unity
    Assets/Scenes/IntroTutorial.unity (tutorial level)
    Assets/Scripts/EnemiesandNPC/EnemyNPC.cs, LoreNPC.cs, NPCDialogueUI.cs, NPCLore.cs, Turret.cs, TurretBall.cs
    Assets/Scripts/LevelMechanics/PortalAppearance.cs (door changes colour with pieces)
    Assets/Prefabs/NPC Stuff/ (Enemy NPC, Kind NPC, NPC Dialogue UI, NPCPortrait, Penguin)
    Assets/Prefabs/Turrets/ (Turret, Turret Ball)
    Assets/Prefabs/Mountain/ and the shared ice environment assets
    Assets/Resources/ThirdPartyCredits.txt (credits and licences screen)
    Assets/Scripts/Player/PlayerFootsteps.cs

Sarvagnya Vijay - player, animations, items and abilities, level hub
    Assets/Scripts/PlayerController.cs, ThirdPersonCamera.cs (movement, dash, double jump)
    Assets/Scripts/Player/PlayerAnimation.cs and the penguin player/NPC animations
    Assets/Scripts/Inventory/Invisibility.cs, Snowball.cs
    Assets/Resources/Inventory/ (HealthPotion, InvisPotion, MaxHeart, Snowball pickups and the snowball projectile)
    Assets/Scripts/LevelMechanics/GameProgression.cs, LevelPortal.cs, QuestMarker.cs
    Assets/Scenes/LabyrinthFloorSarv.unity
    Assets/Scenes/IntroTutorial.unity (hub: village elder dialogue, level ordering)
    Assets/Scenes/playerMotion_testScene.unity

Aryan Roy - camera, shop, level
    Assets/Scenes/LabyrinthFloorAryan.unity
    Camera movement with mouse control and NavMesh bake for the level
    Shop (CONFIRM files)

Anish Reddy - menus and GUI, original level
    Assets/Scenes/LabyrinthFloor01.unity
    Assets/GUIAndLevelDesign/Scripts/PenguinMenuController.cs (start, pause, settings,
      win and lose menus), MenuStateTrigger.cs, PuzzlePieceDisplay.cs,
      LevelRuntimeBootstrap.cs
    Assets/GUIAndLevelDesign/Editor/LevelBuilder.cs, LevelHubIntegrator.cs

Dhruv Hinanshu Patel - level, glide, level mechanics
    Assets/Scenes/Labyrinth Floor Dhruv.unity
    Assets/Scripts/LevelMechanics/Checkpoint.cs, CheckpointPopup.cs, Hazard.cs,
      DisappearingPlatform.cs, LevelSpawnPoint.cs
    Assets/Scripts/Inventory/AlbatrossFeatherPickup.cs, GlidePickup.cs
    Assets/AlbatrossFeather/AlbatrossFeatherAnimation.cs (glide ability and its pickup)

-------------------------------------------------------------------------------
5. THIRD-PARTY ASSETS AND CREDITS
-------------------------------------------------------------------------------
  Music: "Melodic Winter" - Blue Lava Music, CC BY-SA 4.0
  Sound effects: Kenney (kenney.nl), CC0 1.0
  Footsteps - Essentials - Nox_Sound
  Models: 3D Low Poly Environment Assets (MochiModels), Cartoon Rock Wall (Golem Kin
    Games), 3D Low-Poly Rocks (Cosmoart), Free Pack - Rocks Stylized (PolyOne Studio),
    Mountain Pack Vol. 01 (LuciSoft), Stylized Penguin Free Lite (Hosh Studio),
    Fatty Poly Turret Free (Fatty War)
  Textures and materials: Yughues Free Nature Materials, FREE Stylized Textures - RPG
    Environment (Blink), Stylize Snow Texture (LowlyPoly), Snow Textures (FreeStylized.com)
  Shaders and skyboxes: AQUIS Water Toon Shader (AureDevGames), ColorSkies (Pulsar Bytes),
    kMirrors (Matt Dean, MIT)
  Fonts: Silkscreen, Quicksand, Fredoka (SIL Open Font License 1.1)
  The in-game credits screen (Assets/Resources/ThirdPartyCredits.txt) has the full list.
