using UnityEngine;
using System.Text.RegularExpressions;

public class NPCDialogueUI : MonoBehaviour
{
    private LoreNPC currentNPC;
    private PlayerController playerController;
    private PenguinMenuController menu;

    [Header("Dialogue Appearance")]
    public Font dialogueFont;
    public int dialogueFontSize = 28;
    public float typingSpeed = 40f;

    [Header("Penguin Portrait")]
    public RenderTexture penguinPortrait;
    public float floatingSpeed = 2f;
    public float floatingHeight = 8f;

    private string[] sentences;
    private int sentenceIndex;
    private float visibleCharacters;
    private DialogueChoice[] choices;

    private bool showingChoices = false;
    private bool showingResponse = false;
    private bool showingRewardDialogue = false;
    private bool allowsReward = false;
    private bool rewardFailed = false;
    private bool repeatConversation = false;
    private Vector2 tutorialScrollPosition = Vector2.zero;

    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle buttonStyle;
    private GUIStyle hintStyle;

    public bool IsOpen
    {
        get { return currentNPC != null; }
    }

    void Start()
    {
        menu = FindFirstObjectByType<PenguinMenuController>();
    }

    public void OpenDialogue(LoreNPC npc)
    {
        if (IsOpen || (menu != null && !menu.IsGameplayActive))
        {
            return;
        }

        currentNPC = npc;

        showingChoices = false;
        showingResponse = false;
        showingRewardDialogue = false;
        allowsReward = false;
        rewardFailed = false;

        repeatConversation = npc.HasTalked;

        if (npc.isTutorialNPC)
        {
            repeatConversation = false;
            choices = NPCLore.GetTutorialChoices();

            if (npc.HasCompletedIntroduction)
            {
                showTutorialQuestions();
            }
            else
            {
                setDialogue(NPCLore.GetTutorialIntroduction());
            }
        }
        else if (repeatConversation)
        {
            setDialogue("It was nice talking to you, friend! Good luck on your journey!");
        }
        else
        {
            choices = NPCLore.GetChoices(npc.dialogueNumber);
            setDialogue(npc.dialogueText);
        }

        playerController = npc.player.GetComponent<PlayerController>();

        if (playerController != null)
        {
            playerController.isInDialogue = true;
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void setDialogue(string dialogue)
    {
        sentences = Regex.Split(dialogue.Trim(), @"(?<=[.!?])\s+");
        sentenceIndex = 0;
        visibleCharacters = 0f;
    }

    void showTutorialQuestions()
    {
        showingChoices = true;
        showingResponse = false;
        tutorialScrollPosition = Vector2.zero;
        setDialogue("What can I help you with?");
    }

    void Update()
    {
        if (!IsOpen)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseDialogue();
            return;
        }

        if (!showingChoices && !rewardFailed)
        {
            visibleCharacters += typingSpeed * Time.unscaledDeltaTime;

            if (Input.GetKeyDown(KeyCode.Space))
            {
                continueDialogue();
            }
        }
    }

    void continueDialogue()
    {
        if (visibleCharacters < sentences[sentenceIndex].Length)
        {
            visibleCharacters = sentences[sentenceIndex].Length;
            return;
        }

        if (sentenceIndex < sentences.Length - 1)
        {
            sentenceIndex++;
            visibleCharacters = 0f;
        }
        else if (currentNPC.isTutorialNPC)
        {
            if (!currentNPC.HasCompletedIntroduction)
            {
                currentNPC.CompleteIntroduction();
                CloseDialogue();
            }
            else
            {
                showTutorialQuestions();
            }
        }
        else if (repeatConversation)
        {
            CloseDialogue();
        }
        else if (choices.Length == 0)
        {
            CloseDialogue();
        }
        else if (showingRewardDialogue)
        {
            // Wait for the player to accept or leave.
            return;
        }
        else if (showingResponse)
        {
            if (allowsReward &&
                !currentNPC.HasGivenReward &&
                currentNPC.rewardType != NPCRewardType.None)
            {
                showingRewardDialogue = true;
                setDialogue(currentNPC.GetRewardDialogue());
            }
            else
            {
                CloseDialogue();
            }
        }
        else
        {
            showingChoices = true;
        }
    }

    void selectResponse(DialogueChoice choice, int choiceIndex)
    {
        showingChoices = false;
        showingResponse = true;

        if (currentNPC.isTutorialNPC)
        {
            setDialogue(choice.npcResponse);
            return;
        }

        currentNPC.CompleteConversation(choiceIndex);

        allowsReward = currentNPC.rewardType != NPCRewardType.None;

        setDialogue(choice.npcResponse);
    }

    public void CloseDialogue()
    {
        if (playerController != null)
        {
            playerController.isInDialogue = false;
        }

        if (currentNPC != null)
        {
            currentNPC.EndDialogue();
        }

        repeatConversation = false;
        currentNPC = null;
        showingChoices = false;
        showingResponse = false;
        showingRewardDialogue = false;
        rewardFailed = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnGUI()
    {
        if (!IsOpen)
        {
            return;
        }

        BuildStyles();

        // Dim the background.
        Color oldColor = GUI.color;
        GUI.color = new Color(0.01f, 0.03f, 0.06f, 0.55f);

        GUI.DrawTexture(
            new Rect(0, 0, Screen.width, Screen.height),
            Texture2D.whiteTexture);

        GUI.color = oldColor;

        float width = Mathf.Min(Screen.width * 0.85f, 1100f);
        float height = Mathf.Min(Screen.height * 0.6f, 480f);

        Rect panel = new Rect(
            (Screen.width - width) / 2f,
            Screen.height - height - 35f,
            width,
            height
        );

        GUI.Box(panel, GUIContent.none, panelStyle);

        float portraitWidth = 0f;

        // Draw the optional floating penguin.
        if (penguinPortrait != null)
        {
            portraitWidth = panel.width * 0.24f;

            float floatingOffset = Mathf.Sin(
                Time.unscaledTime * floatingSpeed) * floatingHeight;

            Rect portrait = new Rect(
                panel.x + 10f,
                panel.y + floatingOffset,
                portraitWidth,
                panel.height - 20f
            );

            GUI.DrawTexture(
                portrait,
                penguinPortrait,
                ScaleMode.ScaleToFit,
                true);
        }

        GUILayout.BeginArea(new Rect(
            panel.x + portraitWidth + 30f,
            panel.y + 20f,
            panel.width - portraitWidth - 60f,
            panel.height - 40f
        ));

        GUILayout.Label(currentNPC.isTutorialNPC ? "Village Elder" : "Friendly Penguin", titleStyle);
        GUILayout.Space(15f);

        if (rewardFailed)
        {
            GUILayout.Label(
                "Your inventory is full! Make some room and come back for your potion.",
                textStyle
            );
        }
        else if (showingChoices)
        {
            GUILayout.Label(currentNPC.isTutorialNPC ? "What can I help you with?" : "What would you like to say?", textStyle);
            GUILayout.Space(10f);

            if (currentNPC.isTutorialNPC)
            {
                tutorialScrollPosition = GUILayout.BeginScrollView(
                    tutorialScrollPosition, GUILayout.ExpandHeight(true));
            }

            for (int i = 0; i < choices.Length; i++)
            {
                if (GUILayout.Button(
                    choices[i].playerResponse,
                    buttonStyle,
                    GUILayout.MinHeight(45f)))
                {
                    selectResponse(choices[i], i);
                    break;
                }

                GUILayout.Space(8f);
            }

            if (currentNPC.isTutorialNPC)
            {
                GUILayout.EndScrollView();
            }
        }
        else
        {
            string sentence = sentences[sentenceIndex];

            int characterCount = Mathf.Min(
                (int)visibleCharacters,
                sentence.Length);

            GUILayout.Label(
                sentence.Substring(0, characterCount),
                textStyle);
        }

        GUILayout.FlexibleSpace();

        bool sentenceFinished =
            visibleCharacters >= sentences[sentenceIndex].Length;

        bool lastSentence =
            sentenceIndex == sentences.Length - 1;

        GUILayout.BeginHorizontal();

        if (rewardFailed)
        {
            if (GUILayout.Button("CLOSE", buttonStyle))
            {
                CloseDialogue();
            }
        }
        else if (showingRewardDialogue &&
                 sentenceFinished && lastSentence)
        {
            if (GUILayout.Button("ACCEPT", buttonStyle))
            {
                if (currentNPC.GiveReward())
                {
                    CloseDialogue();
                }
                else
                {
                    rewardFailed = true;
                }
            }
        }
        else if (!showingChoices)
        {
            GUILayout.Label(
                sentenceFinished ?
                "SPACE  -  Continue" :
                "SPACE  -  Skip typing",
                hintStyle);
        }

        GUILayout.FlexibleSpace();

        if (GUILayout.Button("LEAVE", buttonStyle,
            GUILayout.Width(110f)))
        {
            CloseDialogue();
        }

        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    void BuildStyles()
    {
        if (panelStyle != null)
        {
            return;
        }

        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background =
            MakeTexture(new Color(0.04f, 0.10f, 0.17f, 0.97f));

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.alignment = TextAnchor.MiddleLeft;
        titleStyle.fontSize = 26;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor =
            new Color(0.55f, 0.85f, 1f);

        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.alignment = TextAnchor.UpperLeft;
        textStyle.fontSize = dialogueFontSize;
        textStyle.wordWrap = true;
        textStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 18;
        buttonStyle.wordWrap = true;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.padding = new RectOffset(15, 15, 10, 10);

        buttonStyle.normal.background =
            MakeTexture(new Color(0.12f, 0.23f, 0.34f));

        buttonStyle.hover.background =
            MakeTexture(new Color(0.20f, 0.40f, 0.55f));

        buttonStyle.active.background =
            MakeTexture(new Color(0.25f, 0.48f, 0.65f));

        buttonStyle.normal.textColor = Color.white;
        buttonStyle.hover.textColor = Color.white;
        buttonStyle.active.textColor = Color.white;

        hintStyle = new GUIStyle(GUI.skin.label);
        hintStyle.fontSize = 16;
        hintStyle.normal.textColor =
            new Color(0.65f, 0.78f, 0.88f);

        if (dialogueFont != null)
        {
            titleStyle.font = dialogueFont;
            textStyle.font = dialogueFont;
            buttonStyle.font = dialogueFont;
            hintStyle.font = dialogueFont;
        }
    }

    Texture2D MakeTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }
}
