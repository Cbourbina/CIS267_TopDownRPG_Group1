using UnityEngine;

public class Enemy : MonoBehaviour
{
    Rigidbody2D rb;
    private Transform player;

    //how fast the enemy moves
    [SerializeField]
    private float moveSpeed = 3f;
    //how close the player has to be before the enemy starts chasing

    [SerializeField]
    private float detectionRange = 8f;
    //The range in which the enemy stops for a ranged attack

    [SerializeField]
    private float attackRange = 1.5f;
    //how much damage the enemy does per hit

    [SerializeField]
    private int contactDamage = 10;
    //seconds between hits so the player is not drained instantly

    [SerializeField]
    private float damageCooldown = 1f;
    private float nextDamageTime;
    //IWeapon allows either the ranged or melee scripts to be accessed based on the prefab
    private IWeapon equippedWeapon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //Gets weapon from enemys hand
        equippedWeapon = GetComponentInChildren<IWeapon>();

        //find the player by its tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void FixedUpdate()
    {
        moveEnemy();
    }

    private void moveEnemy()
    {
        //nothing to chase if the player does not exist (for example, after death)
        if (player == null)
        {
            return;
        }

        //distance from the enemy to the player
        float distance = Vector2.Distance(rb.position, player.position);

        if (distance <= detectionRange)
        {
            //line from the enemy to the player, shrunk to a length of 1 so it only gives a direction
            Vector2 direction = ((Vector2)player.position - rb.position).normalized;

            //Angle to rotate enemy to aim at the player that is offset by 90 degrees
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;

            //Stops enemy when in range and attempts attack
            if (equippedWeapon != null && distance <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                equippedWeapon.tryAttack();
            }
            //Else continue to move toward player
            else
            {
                rb.linearVelocity = direction * moveSpeed;
            }
        }
        else
        {
            //the player is too far away, so stand still
            rb.linearVelocity = Vector2.zero;
        }
    }

    //runs every physics frame while the enemy is touching something
    private void OnCollisionStay2D(Collision2D collision)
    {
        //only hurt the player, and only once per cooldown
        if (collision.gameObject.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            Health playerHealth = collision.gameObject.GetComponent<Health>();

            if (playerHealth != null)
            {
                //uses Cole's existing damage method
                playerHealth.decreaseHealth(contactDamage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}
