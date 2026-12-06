using System.Runtime.Versioning;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PenguinMenuController : MonoBehaviour
{
    private const int JumpPotionPrice = 5;
    private const int HealthPotionPrice = 3;

    public enum ScreenState
    {
        Start,
        Playing,
        Settings,
        Paused,
        Win,
        Lose,
        PermaLose,
        Shop,
        Credits
    }
    [SerializeField] private ScreenState currentScreen = ScreenState.Start;

    private ScreenState settingsReturnScreen = ScreenState.Start;
    private ScreenState shopReturnScreen = ScreenState.Win;
    private GUIStyle titleStyle;
    private GUIStyle subtitleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle panelStyle;
    private GUIStyle labelStyle;
    private GUIStyle leftLabelStyle;
    private Inventory shopInventory;
    private Sprite jumpPotionIcon;
    private Sprite healthPotionIcon;
    private string shopMessage = "";
    private PlayerController cachedPlayer;

    private string pickupMessage = "";
    private float pickupMessageTimer = 0f;
    private bool hasShownJumpPotion = false;
    private bool hasShownHealthPotion = false;
    private bool hasShownInvisPotion = false;
    private const float PickupMessageDuration = 3.5f;
    private TextAsset creditsFile;
    private Vector2 creditsScrollPosition = Vector2.zero;
    private Vector2 shopScrollPosition = Vector2.zero;
    private GUIStyle creditsStyle;
    public ScreenState CurrentScreen => currentScreen;
    public bool IsGameplayActive => currentScreen == ScreenState.Playing;
    private float survivalTime = 0f;
    private float deathScreenTime = 0f;
    private GUIStyle deathTitleStyle;
    private GUIStyle deathSubtitleStyle;
    private GUIStyle deathMessageStyle;

    private void Awake()
    {
        jumpPotionIcon = Resources.Load<Sprite>("Inventory/JumpPotionIcon");
        healthPotionIcon = Resources.Load<Sprite>("Inventory/HealthPotionIcon");
        if (jumpPotionIcon == null)
        {
            Debug.LogError("Jump potion icon is missing at Resources/Inventory/JumpPotionIcon.");
        }
        if (!GameProgression.hasShownStartMenu)
        {
            GameProgression.hasShownStartMenu = true;
            ApplyScreenState(ScreenState.Start);
        }
        else
        {
            ApplyScreenState(ScreenState.Playing);
        }
        creditsFile = Resources.Load<TextAsset>("ThirdPartyCredits");
        ApplyScreenState(currentScreen);
    }

    private void QuitGame()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else   
        Application.Quit();
    #endif
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus || currentScreen != ScreenState.Playing)
        {
            return;
        }

        cachedPlayer ??= FindFirstObjectByType<PlayerController>();
        if (cachedPlayer == null || !cachedPlayer.isInDialogue)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    private void Update()
    {
        if (currentScreen == ScreenState.Playing)
        {
            survivalTime += Time.deltaTime;
        }

        if (currentScreen == ScreenState.PermaLose)
        {
            deathScreenTime += Time.unscaledDeltaTime;
        }

        if (pickupMessageTimer > 0f)
        {
            pickupMessageTimer -= Time.unscaledDeltaTime;
        }

        // sent every frame because the AudioManager is created after this object's Awake
        AudioManager.SetMenuOpen(currentScreen != ScreenState.Playing);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentScreen == ScreenState.Playing)
            {
                ApplyScreenState(ScreenState.Paused);
            }
            else if (currentScreen == ScreenState.Paused)
            {
                ApplyScreenState(ScreenState.Playing);
            }
            else if (currentScreen == ScreenState.Settings)
            {
                ApplyScreenState(settingsReturnScreen);
            }
            else if (currentScreen == ScreenState.Shop)
            {
                ApplyScreenState(shopReturnScreen);
            }
            else if (currentScreen == ScreenState.Credits)
            {
                ApplyScreenState(ScreenState.Start);
            }
        }
    }

    private static bool ClickButton(string text, GUIStyle style, params GUILayoutOption[] options)
    {
        bool pressed = GUILayout.Button(text, style, options);
        if (pressed)
        {
            AudioManager.PlaySfx("ui_click");
        }
        return pressed;
    }

    public void ShowWin()
    {
        if (currentScreen == ScreenState.Playing)
        {
            AudioManager.PlayStinger("win");
            ApplyScreenState(ScreenState.Win);
        }
    }

    public void ShowLose()
    {
        if (currentScreen == ScreenState.Playing)
        {
            AudioManager.PlayStinger("lose");
            ApplyScreenState(ScreenState.Lose);
        }
    }

    public void ShowPermanentLose()
    {
        if (currentScreen == ScreenState.Playing)
        {
            AudioManager.PlayStinger("lose");
            ApplyScreenState(ScreenState.PermaLose);
        }
    }

    public void ShowPickupMessage(string message)
    {
        pickupMessage = message;
        pickupMessageTimer = PickupMessageDuration;
    }

    public void NotifyJumpPotionPickup()
    { 
        if (!hasShownJumpPotion)
        {
            hasShownJumpPotion = true;
            ShowPickupMessage("JUMP POTION ACQUIRED! USE IT TO BOOST YOUR JUMP HEIGHT");
        }
    }

    public void NotifyHealthPotionPickup()
    {
        if (!hasShownHealthPotion)
        {
            hasShownHealthPotion = true;
            ShowPickupMessage("HEALTH POTION ACQUIRED! USE IT TO HEAL 1 HEART");
        }
    }
    public void NotifyInvisPotionPickup()
    {
        if (!hasShownInvisPotion)
        {
            hasShownInvisPotion = true;
            ShowPickupMessage("INVISIBILITY POTION ACQUIRED! USE IT TO SNEAK PAST ENEMIES");
        }
    }

    private void OnGUI()
    {
        BuildStyles();

        if (currentScreen == ScreenState.Playing)
        {
            DrawHud();
            return;
        }

        DrawDimmer();
        float panelWidth = 580f;
        float panelHeight = 650f;

        Rect panel = new Rect((Screen.width - panelWidth) * 0.5f, (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);
        GUI.Box(panel, GUIContent.none, panelStyle);

        GUILayout.BeginArea(new Rect(panel.x + 55f, panel.y + 42f, panel.width - 110f, panel.height - 84f));
        switch (currentScreen)
        {
            case ScreenState.Start:
                DrawStartMenu();
                break;
            case ScreenState.Settings:
                DrawSettingsMenu();
                break;
            case ScreenState.Paused:
                DrawPauseMenu();
                break;
            case ScreenState.Win:
                DrawEndMenu(true);
                break;
            case ScreenState.Lose:
                DrawEndMenu(false);
                break;
            case ScreenState.PermaLose:
                DrawPermaLoseMenu();
                break;
            case ScreenState.Shop:
                DrawShop();
                break;
            case ScreenState.Credits:
                DrawCreditsMenu();
                break;
        }
        GUILayout.EndArea();
    }

    private void DrawStartMenu()
    {
        GUILayout.Label("RTX PENGUINS", titleStyle);
        GUILayout.Label("GLACIAL ADVENTURE", subtitleStyle);
        GUILayout.FlexibleSpace();

        if (ClickButton("BEGIN ASCENT", buttonStyle, GUILayout.Height(58f)))
        {
            ApplyScreenState(ScreenState.Playing);
        }
        GUILayout.Space(14f);

        if (ClickButton("SETTINGS", buttonStyle, GUILayout.Height(58f)))
        {
            OpenSettings(ScreenState.Start);
        }
        GUILayout.Space(14f);

        if (ClickButton("CREDITS & LICENSES", buttonStyle, GUILayout.Height(58f)))
        {
            creditsScrollPosition = Vector2.zero;
            ApplyScreenState(ScreenState.Credits);
        }
        GUILayout.Space(14f);

        if (ClickButton("QUIT GAME", buttonStyle, GUILayout.Height(58f)))
        {
            QuitGame();
        }
        GUILayout.FlexibleSpace();
        GUILayout.Label("WASD  MOVE     MOUSE  LOOK     SPACE  JUMP     ESC  PAUSE", labelStyle);
    }

    private void DrawPauseMenu()
    {
        GUILayout.Label("PAUSED", titleStyle);
        GUILayout.Label("THE GLACIERS WAIT", subtitleStyle);

        GUILayout.Space(12f);

        cachedPlayer ??= FindFirstObjectByType<PlayerController>();
        var moveControls = new System.Collections.Generic.List<string>
        {
            "WASD: MOVE",
            "MOUSE: LOOK",
            "SPACE: JUMP"
        };
        if (cachedPlayer?.canDash == true)
        {
            moveControls.Add("SHIFT: DASH");
        }
        if (cachedPlayer?.canDoubleJump == true)
        {
            moveControls.Add("SPACE X2: DOUBLE JUMP");
        }
        if (cachedPlayer?.canCrouch == true)
        {
            moveControls.Add("C: CROUCH");
        }

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.Label(string.Join("\n", moveControls), leftLabelStyle);
        GUILayout.Space(36f);
        GUILayout.Label("E: PICK UP\n1-5: SELECT\nQ: USE", leftLabelStyle);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);

        if (ClickButton("RESUME", buttonStyle, GUILayout.Height(58f)))
        {
            ApplyScreenState(ScreenState.Playing);
        }
        GUILayout.Space(14f);
        if (ClickButton("SETTINGS", buttonStyle, GUILayout.Height(58f)))
        {
            OpenSettings(ScreenState.Paused);
        }
        GUILayout.Space(14f);
        if (ClickButton("RESTART LEVEL", buttonStyle, GUILayout.Height(58f)))
        {
            ReloadLevel();
        }
        GUILayout.Space(14f);
        if (GUILayout.Button("QUIT GAME", buttonStyle, GUILayout.Height(58f)))
        {
            QuitGame();
        }
        GUILayout.FlexibleSpace();
    }

    private void DrawSettingsMenu()
    {
        GUILayout.Label("SETTINGS", titleStyle);
        GUILayout.Label("TUNE YOUR EXPEDITION", subtitleStyle);
        GUILayout.Space(42f);

        GUILayout.Label($"MASTER VOLUME  {Mathf.RoundToInt(AudioListener.volume * 100f)}%", labelStyle);
        AudioListener.volume = GUILayout.HorizontalSlider(AudioListener.volume, 0f, 1f, GUILayout.Height(32f));
        GUILayout.Space(24f);

        bool fullscreen = GUILayout.Toggle(Screen.fullScreen, "  FULLSCREEN", buttonStyle, GUILayout.Height(52f));
        if (fullscreen != Screen.fullScreen)
        {
            Screen.fullScreen = fullscreen;
        }

        GUILayout.Space(14f);
        string qualityName = QualitySettings.names.Length > 0
            ? QualitySettings.names[QualitySettings.GetQualityLevel()]
            : "DEFAULT";
        if (ClickButton($"QUALITY:  {qualityName.ToUpperInvariant()}", buttonStyle, GUILayout.Height(52f)))
        {
            int count = Mathf.Max(1, QualitySettings.names.Length);
            QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel() + 1) % count, true);
        }

        GUILayout.FlexibleSpace();
        if (ClickButton("BACK", buttonStyle, GUILayout.Height(58f)))
        {
            ApplyScreenState(settingsReturnScreen);
        }
    }
    
    private void DrawCreditsMenu()
    {
        GUILayout.Label("CREDITS", titleStyle);
        GUILayout.Label("THE TEAM BEHIND THE GAME", subtitleStyle);
        GUILayout.Space(20f);

        creditsStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = 16,
            wordWrap = true,
            richText = true,
            normal = { textColor = Color.white }
        };

        creditsScrollPosition = GUILayout.BeginScrollView(
            creditsScrollPosition, GUILayout.ExpandHeight(true));

        if (creditsFile != null)
        {
            GUILayout.Label(creditsFile.text, creditsStyle);
        }
        else
        {
            GUILayout.Label("Credits file not found.", creditsStyle);
        }

        GUILayout.EndScrollView();
        GUILayout.Space(14f);

        if (ClickButton("BACK", buttonStyle, GUILayout.Height(58f)))
        {
            ApplyScreenState(ScreenState.Start);
        }
    }

    private void DrawEndMenu(bool won)
    {
        GUILayout.Label(won ? "FLOOR CLEARED" : "EXPEDITION LOST", titleStyle);
        GUILayout.Label(won ? "THE NEXT FLOOR AWAITS" : "THE MACHINES CLAIM ANOTHER", subtitleStyle);
        GUILayout.FlexibleSpace();
        GUILayout.Label(won
            ? "You reached the sealed exit."
            : "A trap ended this attempt.", labelStyle);
        GUILayout.Space(30f);

        if (won)
        {
            if (GUILayout.Button("OPEN SHOP", buttonStyle, GUILayout.Height(50f)))
            {
                OpenShop();
            }

            GUILayout.Space(10f);

            if (ClickButton("PLAY AGAIN", buttonStyle, GUILayout.Height(60f)))
            {
                ReloadLevel();
            }

            GUILayout.Space(10f);

            if (ClickButton("CONTINUE WITH DASH", buttonStyle, GUILayout.Height(50f)))
            {
                ContinueLevel();
            }
        }
        else
        {
            // close menu and unpause to continue from checkpoint
            if (ClickButton("RETRY (CHECKPOINT)", buttonStyle, GUILayout.Height(60f)))
            {
                ApplyScreenState(ScreenState.Playing);
            }
        }
        GUILayout.Space(14f);
        if (GUILayout.Button("QUIT GAME", buttonStyle, GUILayout.Height(58f)))
        {
            QuitGame();
        }
        GUILayout.FlexibleSpace();
    }
    private void DrawPermaLoseMenu()
    {
        cachedPlayer ??= FindFirstObjectByType<PlayerController>();

        int coins = cachedPlayer != null ? cachedPlayer.totalCoinsCollected : 0;
        int pieces = cachedPlayer != null ? cachedPlayer.finalPuzzlePieces : 0;
        int deaths = cachedPlayer != null ? cachedPlayer.totalDeaths : 0;

        int minutes = Mathf.FloorToInt(survivalTime / 60f);
        int seconds = Mathf.FloorToInt(survivalTime % 60f);

        Color previousColor = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(deathScreenTime / 1.5f));

        GUILayout.Label("MISSION FAILED", deathTitleStyle);
        GUILayout.Label("THE CORRUPTION SPREADS", deathSubtitleStyle);

        GUILayout.Space(24f);

        GUILayout.Label(
            "You have failed your task. Your body will now be consumed by the machines you were sent to stop.",
            deathMessageStyle
        );

        GUILayout.Space(24f);

        GUILayout.Label("YOUR FINAL JOURNEY", subtitleStyle);

        GUILayout.Space(14f);

        GUILayout.Label($"COINS COLLECTED: {coins}", labelStyle);
        GUILayout.Label($"PUZZLE PIECES HELD: {pieces}", labelStyle);
        GUILayout.Label($"TIME SURVIVED: {minutes:00}:{seconds:00}", labelStyle);
        GUILayout.Label($"DEATHS: {deaths}", labelStyle);

        GUILayout.Space(20f);

        GUILayout.Label(
            "Penguinland's fate now rests in the hands of another.",
            deathMessageStyle
        );

        GUILayout.FlexibleSpace();

        if (deathScreenTime >= 1.5f)
        {
            if (ClickButton("TRY AGAIN", buttonStyle, GUILayout.Height(58f)))
            {
                ReloadLevel();
            }

            GUILayout.Space(12f);

            if (ClickButton("QUIT GAME", buttonStyle, GUILayout.Height(58f)))
            {
                QuitGame();
            }
        }

        GUI.color = previousColor;
    }

    private void DrawShop()
    {
        GUILayout.Label("EXPEDITION SHOP", titleStyle);
        GUILayout.Label("SPEND YOUR COLLECTED COINS", subtitleStyle);
        GUILayout.Space(24f);
        GUILayout.Label($"COINS: {(shopInventory != null ? shopInventory.coins : 0)}", labelStyle);
        GUILayout.Space(16f);

        shopScrollPosition = GUILayout.BeginScrollView(shopScrollPosition, GUILayout.ExpandHeight(true));

        // for jump potion
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (jumpPotionIcon != null)
        {
            Rect iconRect = GUILayoutUtility.GetRect(22.5f, 31.5f, GUILayout.ExpandWidth(false));
            Rect iconUv = new Rect(3f / 16f, 1f / 16f, 10f / 16f, 14f / 16f);
            GUI.DrawTextureWithTexCoords(iconRect, jumpPotionIcon.texture, iconUv, true);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Label("JUMP BOOST POTION", subtitleStyle);
        float duration = shopInventory != null ? shopInventory.GetComponent<JumpBoost>().duration : 10f;
        GUILayout.Label($"Boosts jump height for {duration:0.#} seconds.", labelStyle);
        GUILayout.Space(8f);

        if (GUILayout.Button($"BUY  -  {JumpPotionPrice} COINS", buttonStyle, GUILayout.Height(58f)))
        {
            BuyPotion("JUMP POTION", jumpPotionIcon, ConsumableType.JumpBoost, JumpPotionPrice);
        }
        GUILayout.Space(16f);

        // for health potion
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (healthPotionIcon != null)
        {
            Rect iconRect = GUILayoutUtility.GetRect(22.5f, 31.5f, GUILayout.ExpandWidth(false));
            Rect iconUv = new Rect(3f / 16f, 1f / 16f, 10f / 16f, 14f / 16f);
            GUI.DrawTextureWithTexCoords(iconRect, healthPotionIcon.texture, iconUv, true);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Label("HEALTH POTION", subtitleStyle);
        GUILayout.Label($"Heals 1 heart.", labelStyle);
        GUILayout.Space(8f);

        if (GUILayout.Button($"BUY  -  {HealthPotionPrice} COINS", buttonStyle, GUILayout.Height(58f)))
        {
            BuyPotion("HEALTH POTION", healthPotionIcon, ConsumableType.HealthPotion, HealthPotionPrice);
        }

        GUILayout.EndScrollView();
        
        if (!string.IsNullOrEmpty(shopMessage))
        {
            GUILayout.Space(8f);
            GUILayout.Label(shopMessage, labelStyle);
        }

        GUILayout.FlexibleSpace();
        if (GUILayout.Button("BACK TO RESULTS", buttonStyle, GUILayout.Height(54f)))
        {
            ApplyScreenState(shopReturnScreen);
        }
    }

    private void DrawHud()
    {
        if (cachedPlayer == null)
        {
            cachedPlayer = FindFirstObjectByType<PlayerController>();
        }

        //GUI.Label(new Rect(24f, 18f, 460f, 36f), "FLOOR 01  •  FIND THE FOUR PIECE MARKERS", labelStyle);

        // int hearts = cachedPlayer != null ? cachedPlayer.currHearts : 3;
        // string heartString = "HEALTH: " + new string('♥', Mathf.Max(0, hearts));
        
        // GUI.Label(new Rect(24f, 54f, 200f, 30f), heartString, labelStyle);
        //GUI.Label(new Rect(24f, Screen.height - 42f, 520f, 30f), "WASD MOVE   •   SPACE JUMP   •   ESC PAUSE", labelStyle);


        if (pickupMessageTimer > 0f)
        {
            float bannerWidth = 640f;
            float bannerHeight = 50f;
            float bannerX = (Screen.width - bannerWidth) * 0.5f;
            float bannerY = 64f;

            Rect bannerRect = new Rect(bannerX, bannerY, bannerWidth, bannerHeight);
            GUI.Box(bannerRect, GUIContent.none, panelStyle);
            GUI.Label(bannerRect, pickupMessage, labelStyle);
        }
    }

    private void OpenSettings(ScreenState returnScreen)
    {
        settingsReturnScreen = returnScreen;
        ApplyScreenState(ScreenState.Settings);
    }

    public void OpenShop()
    {
        if (currentScreen != ScreenState.Win && currentScreen != ScreenState.Playing)
        {
            return;
        }

        shopReturnScreen = currentScreen;
        shopInventory = FindFirstObjectByType<Inventory>();
        shopMessage = "";
        ApplyScreenState(ScreenState.Shop);
    }

    private void BuyPotion(string itemName, Sprite iconPath, ConsumableType type, int price)
    {
        if (shopInventory == null)
        {
            shopMessage = "INVENTORY IS UNAVAILABLE.";
            return;
        }

        InventorySlot potion = new InventorySlot
        {
            itemName = itemName,
            icon = iconPath,
            isConsumable = true,
            consumable = type
        };

        if (shopInventory.TryPurchase(potion, price))
        {
            shopMessage = itemName + " PURCHASED!";
        }
        else if (shopInventory.coins < price)
        {
            shopMessage = "NOT ENOUGH COINS.";
        }
        else
        {
            shopMessage = "INVENTORY FULL.";
        }
    }

    public void ReloadLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ContinueLevel()
    {
        // unlock dash upon completion of level
        PlayerController player = FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            player.canDash = true;

            PlayerPuzzlePiece inventory = player.GetComponent<PlayerPuzzlePiece>();
            if (inventory != null)
            {
                inventory.ClearInventory();
            }
        }

        ApplyScreenState(ScreenState.Playing);
    }

    public void ApplyScreenState(ScreenState state)
    {
        currentScreen = state;
        bool gameplay = state == ScreenState.Playing;
        Time.timeScale = gameplay ? 1f : 0f;
        Cursor.visible = !gameplay;
        Cursor.lockState = gameplay ? CursorLockMode.Locked : CursorLockMode.None;
    }

    private void DrawDimmer()
    {
        Color previous = GUI.color;

        if (currentScreen == ScreenState.PermaLose)
        {
            GUI.color = new Color(0.12f, 0.01f, 0.02f, 0.97f);
        }
        else
        {
            GUI.color = new Color(0.015f, 0.035f, 0.07f, 0.88f);
        }

        GUI.DrawTexture(
            new Rect(0f, 0f, Screen.width, Screen.height),
            Texture2D.whiteTexture
        );

        GUI.color = previous;
    }

    private void BuildStyles()
    {
        Font pixelFont = Resources.Load<Font>("Inventory/Silkscreen");

        if (titleStyle != null)
        {
            return;
        }

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 36,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.25f, 0.9f, 1f) },
            font = pixelFont
        };
        subtitleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.75f, 0.84f, 0.9f) },
            font = pixelFont
        };
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white },
            font = pixelFont
        };
        leftLabelStyle = new GUIStyle(labelStyle)
        {
            alignment = TextAnchor.UpperLeft
        };
        deathTitleStyle = new GUIStyle(titleStyle)
        {
            fontSize = 36,
            normal = { textColor = new Color(0.95f, 0.25f, 0.25f) }
        };

        deathSubtitleStyle = new GUIStyle(subtitleStyle)
        {
            normal = { textColor = new Color(0.8f, 0.4f, 0.4f) }
        };

        deathMessageStyle = new GUIStyle(labelStyle)
        {
            fontSize = 16,
            fontStyle = FontStyle.Normal,
            wordWrap = true,
            normal = { textColor = new Color(0.85f, 0.85f, 0.9f) }
        };
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            font = pixelFont,
            normal = { textColor = Color.white, background = MakeTexture(new Color(0.05f, 0.2f, 0.3f, 0.98f)) },
            hover = { textColor = Color.white, background = MakeTexture(new Color(0.08f, 0.42f, 0.54f, 1f)) },
            active = { textColor = Color.white, background = MakeTexture(new Color(0.1f, 0.58f, 0.68f, 1f)) }
        };
        panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = MakeTexture(new Color(0.025f, 0.08f, 0.13f, 0.98f)) },
            border = new RectOffset(2, 2, 2, 2)
        };
    }

    private static Texture2D MakeTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
