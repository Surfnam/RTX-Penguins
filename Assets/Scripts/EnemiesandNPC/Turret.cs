using UnityEngine;

public class Turret : MonoBehaviour
{
    public GameObject player;
    public GameObject ballPrefab;

    public float secondsBetweenShots = 2f;
    public float maxDistance = 10f;
    public float ballSpeed = 10f;
    public float damage = 10f;

    private float shootTimer = 0f;
    private Invisibility playerInvisibility;

    [Header("Health")]
    public int maxHearts = 1;
    public int currHearts;

    void Start()
    {
        currHearts = maxHearts;

        if (player != null)
        {
            playerInvisibility = player.GetComponent<Invisibility>();
        }
    }

    void Update()
    {
        if (player == null)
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
        bool inSight = false;

        if (!isInvisible && distance <= maxDistance)
        {
            Vector3 direction = player.transform.position - transform.position;
            
            // check if there is a wall between turret and player
            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.gameObject == player)
                {
                    inSight = true;
                    shootTimer += Time.deltaTime;

                    if (shootTimer >= secondsBetweenShots)
                    {
                        shootBall();
                        shootTimer = 0f;
                    }
                }
                else
                {
                    // reset timer if player hides behind a wall
                    shootTimer = 0f;
                }
            }
        }
        else
        {
            shootTimer = 0f;
        }

        AudioManager.SetDanger(this, inSight);
    }

    void OnDisable()
    {
        AudioManager.SetDanger(this, false);
    }

    void shootBall()
    {
        AudioManager.PlaySfx("turret_shot");
        GameObject ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);

        Vector3 direction = player.transform.position - transform.position;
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
}