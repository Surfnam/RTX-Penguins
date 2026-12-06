using UnityEngine;

public class Turret : MonoBehaviour
{
    public GameObject player;
    public GameObject ballPrefab;
    public Transform turretHead;
    public Transform barrelPivot;
    public Transform firePoint;

    public float secondsBetweenShots = 2f;
    public float maxDistance = 10f;
    public float ballSpeed = 10f;
    public float damage = 10f;
    public float rotationSpeed = 90f;
    public float targetHeightOffset = 0.6f;
    private float shootTimer = 0f;
    private Invisibility playerInvisibility;

    [Header("Health")]
    public int maxHearts = 1;
    public int currHearts;

    void Start()
    {
        currHearts = maxHearts;
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player != null)
        {
            playerInvisibility = player.GetComponent<Invisibility>();
        }
    }

    void Update()
    {
        if (player == null || ballPrefab == null ||
            turretHead == null || barrelPivot == null ||
            firePoint == null)
        {
            AudioManager.SetDanger(this, false);
            return;
        }
        
       if (playerInvisibility == null)
        {
            playerInvisibility = player.GetComponent<Invisibility>();
        }

        bool isInvisible = playerInvisibility != null && playerInvisibility.IsInvisible;

        if (!isInvisible)
        {
            rotateTurret();
        }

        Vector3 targetCenter = player.transform.position + Vector3.up * targetHeightOffset;
        float distance = Vector3.Distance(transform.position, player.transform.position);
        bool inSight = false;

        if (!isInvisible && distance <= maxDistance)
        {
            Vector3 direction = targetCenter - firePoint.position;

            // check if there is a wall between turret and the player
            if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.gameObject == player ||
                    hit.collider.transform.IsChildOf(player.transform))
                {
                    inSight = true;
                    shootTimer += Time.deltaTime;

                    if (shootTimer >= secondsBetweenShots &&
                        Vector3.Angle(firePoint.forward, direction) <= 15f)
                    {
                        shootBall();
                        shootTimer = 0f;
                    }
                }
                else
                {
                    shootTimer = 0f;
                }
            }
            else
            {
                shootTimer = 0f;
            }
        }
        else
        {
            shootTimer = 0f;
        }

        AudioManager.SetDanger(this, inSight);
    }

    void rotateTurret()
    {
        Vector3 target = player.transform.position + Vector3.up * targetHeightOffset;

        // rotating turret head (vertical)
        Vector3 headTarget = target;
        headTarget.y = turretHead.position.y;
        turretHead.LookAt(headTarget);

        // barrel rotation (horizontal)
        barrelPivot.LookAt(target);
    }

    void OnDisable()
    {
        AudioManager.SetDanger(this, false);
    }

    void shootBall()
    {
        AudioManager.PlaySfx("turret_shot");

        GameObject ball = Instantiate(ballPrefab, firePoint.position, firePoint.rotation);
        Vector3 direction = (player.transform.position + Vector3.up * targetHeightOffset) - firePoint.position;
        direction.Normalize();

        TurretBall turretBall = ball.GetComponent<TurretBall>();
        turretBall.direction = direction;
        turretBall.speed = ballSpeed;
        turretBall.maxDistance = maxDistance;
        turretBall.damage = damage;
    }

    void OnCollisionEnter(Collision collision)
    {
        CheckItemHit(collision.gameObject);
    }

    void CheckItemHit(GameObject hitObject)
    {
        if (hitObject.CompareTag("WeaponItem"))
        {
            currHearts--;

            if (currHearts <= 0)
            {
                AudioManager.SetDanger(this, false);
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        CheckItemHit(other.gameObject);
    }
}
