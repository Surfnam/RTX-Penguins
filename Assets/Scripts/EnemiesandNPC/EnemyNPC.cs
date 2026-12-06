
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyNPC : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private Animator animator;
    private Invisibility playerInvisibility;

    public GameObject player;

    [Header("Patrol Settings")]
    public Vector3 areaCenter;
    public Vector3 areaSize = new Vector3(10f, 5f, 10f);
    public float patrolSpeed = 1.5f;
    public float minWaitTime = 2f;
    public float maxWaitTime = 5f;

    [Header("Chase Settings")]
    public float chaseSpeed = 3.5f;
    public float detectionDistance = 6f;

    [Header("Attack Settings")]
    public float damage = 10f;
    public float bounceDistance = 2f;
    public float captureDistance = 2f;
    public float attackCooldown = 2f;

    [Header("Health")]
    public int maxHearts = 1;
    public int currHearts;

    private bool bouncing = false;
    private bool chasing = false;
    private bool waiting = true;
    private bool isDead = false;
    private float waitTimer = 0f;
    private float waitTime;
    private float nextAttackTime = 0f;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        areaCenter = transform.position;
        currHearts = maxHearts;
        navMeshAgent.speed = patrolSpeed;
        waitTime = Random.Range(minWaitTime, maxWaitTime);

        if (player != null)
        {
            playerInvisibility = player.GetComponent<Invisibility>();
        }
    }

    void Update()
    {
        if (animator != null && navMeshAgent != null && !isDead)
        {
            animator.SetFloat("Speed", navMeshAgent.velocity.magnitude);
        }

        if (isDead || player == null || !navMeshAgent.isActiveAndEnabled ||
            !navMeshAgent.isOnNavMesh)
        {
            AudioManager.SetDanger(this, false);
            return;
        }

        if (playerInvisibility == null)
        {
            playerInvisibility = player.GetComponent<Invisibility>();
        }

        bool isInvisible = playerInvisibility != null && playerInvisibility.IsInvisible;
        float distance = Vector3.Distance(transform.position, player.transform.position);
        bool playerNear = distance <= detectionDistance && !isInvisible;

        AudioManager.SetDanger(this, playerNear);

        if (bouncing)
        {
            if (!navMeshAgent.pathPending &&
                (!navMeshAgent.hasPath ||
                navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance))
            {
                bouncing = false;
                startWaiting();
            }

            return;
        }
        else if (playerNear)
        {
            chasing = true;
            navMeshAgent.speed = chaseSpeed;

            bool reachable = moveToPosition(player.transform.position);

            if (reachable && distance <= captureDistance &&
                Time.time >= nextAttackTime)
            {
                hitPlayer();
            }
        }
        else
        {
            if (chasing)
            {
                chasing = false;
                navMeshAgent.ResetPath();
                startWaiting();
            }

            navMeshAgent.speed = patrolSpeed;
            patrol();
        }
    }

    void patrol()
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
        else if (!navMeshAgent.pathPending &&
                 (!navMeshAgent.hasPath ||
                  navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance))
        {
            startWaiting();
        }
    }

    void startWaiting()
    {
        waiting = true;
        waitTimer = 0f;
        waitTime = Random.Range(minWaitTime, maxWaitTime);
    }

    void moveToRandomPosition()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 position;

            position.x = Random.Range(areaCenter.x - areaSize.x / 2f,
                                      areaCenter.x + areaSize.x / 2f);

            position.y = Random.Range(areaCenter.y - areaSize.y / 2f,
                                      areaCenter.y + areaSize.y / 2f);

            position.z = Random.Range(areaCenter.z - areaSize.z / 2f,
                                      areaCenter.z + areaSize.z / 2f);

            if (moveToPosition(position))
            {
                return;
            }
        }

        startWaiting();
    }

    bool moveToPosition(Vector3 position)
    {
        NavMeshHit hit;

        if (NavMesh.SamplePosition(position, out hit, 2f, navMeshAgent.areaMask))
        {
            NavMeshPath path = new NavMeshPath();

            if (navMeshAgent.CalculatePath(hit.position, path) &&
                path.status == NavMeshPathStatus.PathComplete)
            {
                return navMeshAgent.SetDestination(hit.position);
            }
        }

        navMeshAgent.ResetPath();
        return false;
    }

    void hitPlayer()
    {
        PlayerController playerController = player.GetComponent<PlayerController>();

        if (playerController == null)
        {
            return;
        }

        // Calculate the bounce direction before the player respawns.
        Vector3 direction = transform.position - player.transform.position;
        direction.y = 0f;
        direction.Normalize();

        Vector3 destination = transform.position + direction * bounceDistance;

        AudioManager.PlaySfx("enemy_hit");

        // Remove one heart from the player.
        nextAttackTime = Time.time + attackCooldown;
        playerController.Die();

        bouncing = moveToPosition(destination);

        if (!bouncing)
        {
            startWaiting();
        }
    }

    void OnDisable()
    {
        AudioManager.SetDanger(this, false);
    }

    void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? areaCenter : transform.position;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, areaSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, captureDistance);
    }

    void OnCollisionEnter(Collision collision)
    {
        CheckItemHit(collision.gameObject);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        AudioManager.SetDanger(this, false);

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        if (navMeshAgent != null && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }
        Destroy(gameObject, 0.85f);
    }

    void CheckItemHit(GameObject hitObject)
    {
        if (hitObject.CompareTag("WeaponItem"))
        {
            currHearts--;

            if (currHearts <= 0)
            {
                Die();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        CheckItemHit(other.gameObject);
    }
}

