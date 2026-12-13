using UnityEngine;

public class Collectable : MonoBehaviour
{
    //heart: how much health it restores
    [SerializeField]
    private int healAmount;

    //green crystal: how many seconds of immunity it gives 
    [SerializeField]
    private float immunitySeconds;

    //gold crystal: how many seconds the speed boost lasts 
    [SerializeField]
    private float speedBoostSeconds;

    //gold crystal: how much faster the player moves
    [SerializeField]
    private float speedMultiplier;
    [SerializeField]
    //purple crystal: how many seconds the weapon power-up lasts
    private float powerUpSeconds;

    //runs when something enters this object's trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        //only the player can pick it up
        if (!other.CompareTag("Player"))
        {
            return;
        }

        //get the scripts on the player that the effects use
        Health health = other.GetComponent<Health>();
        PlayerController controller = other.GetComponent<PlayerController>();

        if (health != null)
        {
            // heal
            if (healAmount > 0)
            {
                health.Heal(healAmount);
            }

            // give immunity
            if (immunitySeconds > 0)
            {
                health.GiveImmunity(immunitySeconds);
            }

            //power up the weapons
            if (powerUpSeconds > 0)
            {
                //cancel an older power-up timer so a second crystal gets its full time
                health.CancelInvoke("EndPowerUp");
                health.SetPoweredUp(true);
                health.Invoke("EndPowerUp", powerUpSeconds);
            }
        }

        // speed the player up
        if (speedBoostSeconds > 0 && controller != null)
        {
            controller.SpeedBoost(speedMultiplier, speedBoostSeconds);
        }

        //the pickup is used up
        Destroy(this.gameObject);
    }
}
