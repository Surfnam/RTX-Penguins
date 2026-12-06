using UnityEngine;
using UnityEngine.AI;

public enum NPCRewardType
{
    None,
    Coins,
    JumpBoostPotion,
    HealthPotion,
    InvisibilityPotion,
    MaxHeartUpgrade
}

[RequireComponent(typeof(NavMeshAgent))]
public class LoreNPC : MonoBehaviour
{
    private NPCDialogueUI dialogueUI;
    private NavMeshAgent navMeshAgent;
    private Animator animator;
    public GameObject player;

    [Header("Patrol Settings")]
    public Vector3 areaCenter;
    public Vector3 areaSize = new Vector3(10f, 5f, 10f);
    public float moveSpeed = 1.5f;
    public float minWaitTime = 2f;
    public float maxWaitTime = 5f;

    [Header("Dialogue Settings")]
    public float interactionDistance = 2f;
    [Min(1)]
    public int dialogueNumber = 1;

    [Header("Tutorial Settings")]
    public bool HasCompletedIntroduction { get; private set; } = false;

    [Header("Village Elder Hub Settings")]
    public bool isVillageElder = false;
    public bool isShopkeeper = false;
    public int requiredTutorialPieces = 4;

    [Header("Scene links")]
    public GameObject anishPortal; // first level? 
    public GameObject zoePortal; // second level
    public GameObject tusharPortal; // third level
    public GameObject aryanPortal; // fourth level
    public GameObject dhruvPortal; // fifth level
    public GameObject sarvPortal; // last level

    public GameObject questMarker;

    [Header("Reward Settings")]
    public NPCRewardType kindReward = NPCRewardType.JumpBoostPotion;
    public NPCRewardType neutralReward = NPCRewardType.Coins;
    public NPCRewardType meanReward = NPCRewardType.None;
    public int coinAmount = 1;
    public Sprite potionIcon;
    public Pickup healthPotion;
    public Pickup invisibilityPotion;

    [HideInInspector]
    public NPCRewardType rewardType = NPCRewardType.None;

    private float waitTimer = 0f;
    private float waitTime;
    private bool waiting = true;
    private bool isTalking = false;
    private bool isPlayerNear = false;
    private bool rewardGiven = false;
    private bool wasPlayerNear = false;
    public bool HasTalked { get; private set; } = false;
    private PlayerController playerController;

    public bool IsPlayerNear
    {
        get { return isPlayerNear; }
    }

    public bool IsTalking
    {
        get { return isTalking; }
    }

    public bool HasGivenReward
    {
        get { return rewardGiven; }
    }

    public string dialogueText
    {
        get { return NPCLore.GetDialogue(dialogueNumber); }
    }

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        Debug.Log("NPC on NavMesh: " + navMeshAgent.isOnNavMesh);
        navMeshAgent.speed = moveSpeed;
        dialogueUI = FindFirstObjectByType<NPCDialogueUI>();
        areaCenter = transform.position;
        waitTime = Random.Range(minWaitTime, maxWaitTime);

        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();

            if (playerController != null)
            {
                playerController.OnPlayerRespawn += ResetConversation;
            }
        }

        if (isVillageElder)
        {
            RefreshHubPortals();
        }
    }

    public bool HasEnoughTutorialPieces()
    {
        if (player == null) return false;
        PlayerPuzzlePiece puzzleInventory = player.GetComponent<PlayerPuzzlePiece>();
        return puzzleInventory != null && puzzleInventory.GetPieceCount() >= requiredTutorialPieces;
    }
    public string GetAndAdvanceElderDialogue()
    {
        bool hasEnoughPieces = HasEnoughTutorialPieces();
        int currentStage = GameProgression.storyStage;

        string text = (currentStage == 0 && !HasCompletedIntroduction && !hasEnoughPieces)
            ? NPCLore.GetTutorialIntroduction()
            : NPCLore.GetElderDialogue(currentStage, hasEnoughPieces);

        if (currentStage == 0)
        {
            HasCompletedIntroduction = true;
            if (hasEnoughPieces)
            {
                PlayerPuzzlePiece pieces = player.GetComponent<PlayerPuzzlePiece>();
                if (pieces != null) pieces.ClearInventory();
                GameProgression.storyStage = 1;
            }
        }
        else if (currentStage == 2)
        {
            GameProgression.storyStage = 3;
            GameProgression.hasUnlockedDash = true;
            if (playerController != null) playerController.canDash = true;
        }
        else if (currentStage == 4)
        {
            GameProgression.storyStage = 5;
            if (playerController != null) playerController.IncreaseMaxHearts();
        }
        else if (currentStage == 6)
        {
            GameProgression.storyStage = 7;
            if (player != null)
            {
                Inventory inventory = player.GetComponent<Inventory>();
                if (inventory != null)
                {
                    inventory.AddCoins(5);
                }
            }
        } else if (currentStage == 8)
        {
            GameProgression.storyStage = 9;
            GameProgression.hasUnlockedDoubleJump = true;
            if (playerController != null) playerController.canDoubleJump = true;
        } else if (currentStage == 10)
        {
            GameProgression.storyStage = 11;
            if (playerController != null) playerController.IncreaseMaxHearts();
        } else if (currentStage == 12)
        {
            GameProgression.storyStage = 12;
        }

        RefreshHubPortals();
        return text;
    }
    public void RefreshHubPortals()
    {
        if (anishPortal != null)  anishPortal.SetActive(GameProgression.storyStage >= 1);
        if (zoePortal != null)    zoePortal.SetActive(GameProgression.storyStage >= 3);
        if (tusharPortal != null) tusharPortal.SetActive(GameProgression.storyStage >= 5);
        if (aryanPortal != null)  aryanPortal.SetActive(GameProgression.storyStage >= 7);
        if (dhruvPortal != null)  dhruvPortal.SetActive(GameProgression.storyStage >= 9);
        if (sarvPortal != null)   sarvPortal.SetActive(GameProgression.storyStage >= 11);

        if (isVillageElder && questMarker != null)
        {
            bool needsAttention = (GameProgression.storyStage <= 12 && GameProgression.storyStage % 2 == 0);
            questMarker.SetActive(needsAttention);
        }
    }

    void Update()
    {
        if (animator != null && navMeshAgent != null)
        {
            animator.SetFloat("Speed", navMeshAgent.velocity.magnitude);
        }

        if (player == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.transform.position);
        isPlayerNear = distance <= interactionDistance;

        // Play a sound when the player first approaches.
        if (isPlayerNear && !wasPlayerNear)
        {
            AudioManager.PlaySfx("npc_chime");
        }

        wasPlayerNear = isPlayerNear;

        if (isTalking)
        {
            return;
        }

        if (isPlayerNear)
        {
            if (navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.ResetPath();
            }

            Vector3 lookPosition = player.transform.position;
            lookPosition.y = transform.position.y;
            transform.LookAt(lookPosition);

            if (Input.GetKeyDown(KeyCode.E) && !isTalking &&
                dialogueUI != null && !dialogueUI.IsOpen)
            {
                if (isShopkeeper)
                {
                    PenguinMenuController menu = FindFirstObjectByType<PenguinMenuController>();
                    if (menu != null && menu.IsGameplayActive)
                    {
                        menu.OpenShop();
                    }
                    return;
                }
                dialogueUI.OpenDialogue(this);
                isTalking = dialogueUI.IsOpen;
            }

            return;
        }

        if (!waiting && !navMeshAgent.pathPending && !navMeshAgent.hasPath)
        {
            waiting = true;
            waitTimer = 0f;
            waitTime = Random.Range(minWaitTime, maxWaitTime);
        }

        if (!isTalking)
        {
            if (waiting)
            {
                waitTimer += Time.deltaTime;

                if (waitTimer >= waitTime)
                {
                    waiting = false;
                    waitTimer = 0f;
                    moveToRandomPosition();
                }
            }
            else if (navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh &&
                     !navMeshAgent.pathPending &&
                     navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                waiting = true;
                waitTime = Random.Range(minWaitTime, maxWaitTime);
            }
        }
    }

    public void EndDialogue()
    {
        isTalking = false;
    }

    public void CompleteIntroduction()
    {
        HasCompletedIntroduction = true;
    }

    public string GetRewardDialogue()
    {
        if (rewardGiven)
        {
            return "It was lovely talking with you again! Stay safe out there, friend!";
        }

        switch (rewardType)
        {
            case NPCRewardType.Coins:
                return "Thanks for stopping to talk! Here, take these coins. They might help you on your journey!";

            case NPCRewardType.JumpBoostPotion:
                return "Here, take this potion. It will help you reach places you couldn't before!";

            case NPCRewardType.HealthPotion:
                return "The journey ahead is dangerous. Take this potion to restore your health!";

            case NPCRewardType.InvisibilityPotion:
                return "Sometimes it is better to avoid danger than confront it. Take this potion to sneak past the corrupted penguins!";

            case NPCRewardType.MaxHeartUpgrade:
                return "Your kindness shows great strength. Please accept this gift to make you stronger on your journey!";
        }

        return "Thanks for listening, friend! Stay safe out there!";
    }

    public bool GiveReward()
    {
        if (rewardGiven)
        {
            return true;
        }

        if (rewardType == NPCRewardType.None)
        {
            rewardGiven = true;
            return true;
        }

        Inventory inventory = player.GetComponent<Inventory>();

        if (inventory == null)
        {
            return false;
        }

        if (rewardType == NPCRewardType.Coins)
        {
            inventory.AddCoins(Mathf.Max(0, coinAmount));
            rewardGiven = true;
            return true;
        }
        else if (rewardType == NPCRewardType.JumpBoostPotion)
        {
            InventorySlot potion = new InventorySlot();
            potion.itemName = "Jump Boost Potion";
            potion.icon = potionIcon;
            potion.isConsumable = true;
            potion.consumable = ConsumableType.JumpBoost;
            potion.count = 1;

            if (inventory.TryAdd(potion))
            {
                rewardGiven = true;
                return true;
            }
        }
        else if (rewardType == NPCRewardType.HealthPotion)
        {
            if (healthPotion != null &&
                inventory.TryAdd(healthPotion.ToSlot()))
            {
                rewardGiven = true;
                return true;
            }
        }
        else if (rewardType == NPCRewardType.InvisibilityPotion)
        {
            if (invisibilityPotion != null &&
                inventory.TryAdd(invisibilityPotion.ToSlot()))
            {
                rewardGiven = true;
                return true;
            }
        }
        else if (rewardType == NPCRewardType.MaxHeartUpgrade)
        {
            PlayerController playerHealth =
                player.GetComponent<PlayerController>();

            if (playerHealth != null)
            {
                playerHealth.IncreaseMaxHearts();
                rewardGiven = true;
                return true;
            }
        }

        return false;
    }

    public void CompleteConversation(int choiceIndex)
    {
        HasTalked = true;

        if (choiceIndex == 0)
        {
            rewardType = kindReward;
        }
        else if (choiceIndex == 1)
        {
            rewardType = neutralReward;
        }
        else
        {
            rewardType = meanReward;
        }
    }

    void ResetConversation()
    {
        if (isTalking && dialogueUI != null)
        {
            dialogueUI.CloseDialogue();
        }

        HasTalked = false;
        rewardGiven = false;
        rewardType = NPCRewardType.None;
        isTalking = false;
    }

    void OnDestroy()
    {
        if (playerController != null)
        {
            playerController.OnPlayerRespawn -= ResetConversation;
        }
    }

    void moveToRandomPosition()
    {
        if (!navMeshAgent.isActiveAndEnabled || !navMeshAgent.isOnNavMesh)
        {
            return;
        }

        for (int i = 0; i < 10; i++)
        {
            Vector3 position;

            position.x = Random.Range(areaCenter.x - areaSize.x / 2f, areaCenter.x + areaSize.x / 2f);
            position.y = Random.Range(areaCenter.y - areaSize.y / 2f, areaCenter.y + areaSize.y / 2f);
            position.z = Random.Range(areaCenter.z - areaSize.z / 2f, areaCenter.z + areaSize.z / 2f);

            NavMeshHit hit;

            if (NavMesh.SamplePosition(position, out hit, 2f, NavMesh.AllAreas))
            {
                NavMeshPath path = new NavMeshPath();

                if (navMeshAgent.CalculatePath(hit.position, path) &&
                    path.status == NavMeshPathStatus.PathComplete)
                {
                    navMeshAgent.SetDestination(hit.position);
                    Debug.Log("NPC found destination: " + hit.position);
                    return;
                }
            }
        }

        Debug.Log("NPC could not find a reachable destination.");
        waiting = true;
        waitTimer = 0f;
        waitTime = Random.Range(minWaitTime, maxWaitTime);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}
