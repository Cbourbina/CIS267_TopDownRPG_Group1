using UnityEngine;

public class Enemy : MonoBehaviour
{
    Rigidbody2D rb;
    private Transform player;

    //how fast the enemy moves
    [SerializeField]
    private float moveSpeed;
    //how close the player has to be before the enemy starts chasing
  
    private float detectionRange;
    //how much damage the enemy does per hit
   
    private int contactDamage;
    //seconds between hits so the player is not drained instantly
  
    private float damageCooldown;
    private float nextDamageTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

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
            rb.linearVelocity = direction * moveSpeed;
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
