using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Transform movementCamera;
    public Animator animator;

    // movement variables
    [Header("Movement Variables")]
    public float moveSpeed = 7f;
    private Vector3 velocity;

    [Header("Crouch Variables")]
    public bool canCrouch = false;

    [Header("Jump Variables")]
    public bool canDoubleJump = false;
    public float baseJumpHeight = 2.2f;
    public float gravity = -20f;
    private bool hasDoubleJumped;
    private bool wasGrounded;

    [Header("Dash Variables")]
    public bool canDash = false;
    private bool isDashing;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1.0f;
    private float dashTimer = 0f;
    private float nextDashTime = 0f;

    [Header("Glide Variables")]
    public bool canGlide = false;
    public float glideFallSpeed = -2.5f;
    public GameObject gliderVisual;
    private bool isGliding = false;

    [Header("Player Health")]
    public int maxHearts = 3;
    public int currHearts;
    public event Action<int> OnPlayerHealthChanged;

    // event actions
    public event Action OnPlayerDeath;
    public event Action OnPlayerRespawn;

    // respawn and death variables
    public Vector3 currentCheckpoint;
    public Vector3 startPoint;
    public float killZThreshold = -15f;
    public int totalDeaths = 0;
    public int totalCoinsCollected = 0;
    public int finalPuzzlePieces = 0;
    private bool isDying = false;

    //NPC dialogue
    public bool isInDialogue = false;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            movementCamera = mainCamera.transform;
        }

        // save starting point and checkpoint
        startPoint = transform.position;
        currentCheckpoint = transform.position;

        maxHearts = GameProgression.playerMaxHearts;
        currHearts = maxHearts;
        OnPlayerHealthChanged?.Invoke(currHearts);

        // pull unlock from persistent state
        canDash = canDash || GameProgression.hasUnlockedDash;
        canDoubleJump = canDoubleJump || GameProgression.hasUnlockedDoubleJump;
        canGlide = canGlide || GameProgression.hasUnlockedGlide;
        
    }

    // Update is called once per frame
    void Update()
    {
        //Checking if the player is in dialogue
        if (isInDialogue)
        {
            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
                animator.SetBool("isDashing", false);
                animator.SetBool("isGrounded", true);
            }
            return;
        }

        // check if player fell off the map
        if (transform.position.y < killZThreshold)
        {
            Die();
        }

        bool grounded = controller.isGrounded;

        // only a real fall makes a landing sound, slope flicker stays quiet
        if (grounded && !wasGrounded && velocity.y < -5f)
        {
            AudioManager.PlaySfx("land");
        }

        wasGrounded = grounded;

        if (grounded && velocity.y < 0f)
        {
            velocity.y = -2f;
            hasDoubleJumped = false;
        }

        if (isInDialogue){
            if (animator != null){
                animator.SetFloat("Speed", 0f);
            }

            return;
        }

        Vector3 finalVelocity = Vector3.zero;
        float horizontalSpeed = 0f;
        
        if (isDashing)
        {
            isGliding = false;
            if (gliderVisual != null && gliderVisual.activeSelf)
            {
                gliderVisual.SetActive(false);
            }
            finalVelocity = HandleDash();
            horizontalSpeed = finalVelocity.magnitude;
        } 
        else
        {
            HandleDashInput();

            Vector3 wasdVelocity = HandleMovement();
            HandleJump(grounded);

            isGliding = canGlide && !grounded && velocity.y < 0f && Input.GetButton("Jump");
            if (gliderVisual != null && gliderVisual.activeSelf != isGliding)
            {
                gliderVisual.SetActive(isGliding);
            }

            ApplyGravity(grounded);

            horizontalSpeed = wasdVelocity.magnitude;

            finalVelocity = wasdVelocity + velocity;
        }

        controller.Move(finalVelocity * Time.deltaTime);

        if (animator != null)
        {
            animator.SetFloat("Speed", horizontalSpeed);
            animator.SetBool("isGrounded", grounded);
            animator.SetBool("isDashing", isDashing);
        }
    }

    Vector3 HandleMovement()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");

        Vector3 cameraForward = movementCamera != null ? movementCamera.forward : Vector3.forward;
        Vector3 cameraRight = movementCamera != null ? movementCamera.right : Vector3.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 newPosition = (cameraRight * hor + cameraForward * vert).normalized;
        Vector3 finalMoveVel = Vector3.zero;

        if (newPosition.sqrMagnitude >= 0.01f)
        {
            if (movementCamera == null)
            {
                transform.forward = Vector3.Slerp(transform.forward, newPosition, Time.deltaTime * 15f);
            }
            finalMoveVel = newPosition * moveSpeed;
        }

        return finalMoveVel;
    }
    
    void HandleJump(bool grounded)
    {
        Vector3 finalVertVel = Vector3.zero;

        if (grounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        if (Input.GetButtonDown("Jump"))
        {
            if (grounded)
            {
                velocity.y = Mathf.Sqrt(baseJumpHeight * -2f * gravity);
                AudioManager.PlaySfx("jump");
            }
            else if (canDoubleJump && !hasDoubleJumped)
            {
                hasDoubleJumped = true;
                velocity.y = Mathf.Sqrt(baseJumpHeight * -2f * gravity);
                AudioManager.PlaySfx("jump");
            }
        }
    }

    private void HandleDashInput()
    {
        if (!canDash)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time >= nextDashTime)
        {
            isDashing = true;
            dashTimer = dashDuration;
            nextDashTime = Time.time + dashCooldown;
            AudioManager.PlaySfx("dash");

            velocity.y = 0f;
        }
    }

    private Vector3 HandleDash()
    {
        Vector3 dashVel = Vector3.zero;

        if (dashTimer > 0f)
        {
            dashVel = transform.forward * dashSpeed;
            dashTimer -= Time.deltaTime;
        } 
        else
        {
            isDashing = false;
        }

        return dashVel;
    }

    private void ApplyGravity(bool grounded)
    {
        velocity.y += gravity * Time.deltaTime;

        if (isGliding && velocity.y < glideFallSpeed)
        {
            velocity.y = glideFallSpeed;
        }

        controller.Move(velocity * Time.deltaTime);
    }
    
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("DashPickup"))
        {
            canDash = true;
            Destroy(hit.gameObject);
            Debug.Log("Dash Unlocked!");
        }
    }

    public void Die()
    {
        if (currHearts <= 0 || isDying)
        {
            return;
        }

        isDying = true;

        totalDeaths++;

        if (currHearts == 1)
        {
            PlayerPuzzlePiece pieces = GetComponent<PlayerPuzzlePiece>();

            if (pieces != null)
            {
                finalPuzzlePieces = pieces.GetPieceCount();
            }
        }
        // decrement curr player health on death
        currHearts--;
        OnPlayerHealthChanged?.Invoke(currHearts);

        AudioManager.PlaySfx("death");

        // trigger death event so inventory drops coins
        OnPlayerDeath?.Invoke();

        if (animator != null)
        {
            animator.SetBool("isDashing", false);
            animator.SetTrigger("Die");
        }

        // teleport back to checkpoint iff currHearts > 0
        if (currHearts > 0)
        {
            StartCoroutine(RespawnRoutine());
        } else
        {
            PenguinMenuController menuController = FindFirstObjectByType<PenguinMenuController>();
            if (menuController != null)
            {
                menuController.ShowPermanentLose();
            } else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            
        }
    }

    private IEnumerator RespawnRoutine()
    {
        isInDialogue = true;
        yield return new WaitForSeconds(0.85f);

        // need to disable controller before teleporting
        controller.enabled = false;
        transform.position = currentCheckpoint;
        controller.enabled = true;

        // drop the fall speed so respawning does not play a landing sound or carry momentum
        velocity = Vector3.zero;
        wasGrounded = true;
        isInDialogue = false;

        // fire respawn event
        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.SetTrigger("Respawn");
        }
        OnPlayerRespawn?.Invoke();
    }

    public bool Heal(int amount = 1)
    {
        if (currHearts >= maxHearts)
        {
            return false;
        }

        currHearts += amount;
        OnPlayerHealthChanged?.Invoke(currHearts);
        return true;
    }

    public void IncreaseMaxHearts()
    {
        maxHearts += 1;
        currHearts += 1;
        GameProgression.playerMaxHearts += 1;
        OnPlayerHealthChanged?.Invoke(currHearts);

    }

    public void ResetPosition()
    {
        controller.enabled = false;
        transform.position = startPoint;
        controller.enabled = true;
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        currentCheckpoint = newPosition;
    }
}