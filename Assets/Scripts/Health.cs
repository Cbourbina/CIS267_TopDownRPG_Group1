using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int maxHealth;
    private int health;
    
    private float immunityTimeLeft;
    public bool isPlayer = false;

    //true while the player's weapons are powered up
    private bool isPoweredUp;


    //Sets health to max when game object is spawned
    private void Awake()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayer)
        {
            GameManager.Instance.currentHealth = health;
        }
        if (health <= 0)
        {
            //if the player died, show the game over screen
            if (CompareTag("Player"))
            {
                GameOverScreen screen = FindFirstObjectByType<GameOverScreen>();
                if (screen != null)
                {
                    screen.gameover(1);
                }
            }

            GameManager.Instance.incrementEnemiesSlain();

            //death or game over
            DropLoot dropLoot = GetComponent<DropLoot>();
            if (dropLoot != null)
            {
                dropLoot.dropLoot();
            }

            if (maxHealth >= 250)
            {
                GameManager.Instance.gameOver(true);
            }

            if (isPlayer)
            {
                GameManager.Instance.gameOver(false);
            }

            Destroy(this.gameObject);
        }

        //count the immunity timer down every frame
        if (immunityTimeLeft > 0)
        {
            immunityTimeLeft -= Time.deltaTime;
        }
    }

    public void decreaseHealth(int damage)
    {
        //no damage while the immunity timer is running
        if (immunityTimeLeft > 0)
        {
            Debug.Log("Immune, no damage. Immunity left: " + immunityTimeLeft);
            return;
        }

        health -= damage;

      
        Debug.Log("Took " + damage + " damage, health is now " + health + " / " + maxHealth);
    }

    //heart fragments call this, health can never go above the max
    public void Heal(int amount)
    {
        health += amount;
        if (health > maxHealth)
        {
            health = maxHealth;
        }

        //show the new health in the Console
        //check to make sure heart is good - bb
        Debug.Log("Healed " + amount + ", health is now " + health + " / " + maxHealth);



    }

    //the green crystal calls this to make the player immune for a few seconds
    public void GiveImmunity(float seconds)
    {
        immunityTimeLeft = seconds;
        Debug.Log("Immunity started");
    }

    public void SetPoweredUp(bool value)
    {
        isPoweredUp = value;
        Debug.Log("Powered up: " + value);
    }

    public bool IsPoweredUp()
    {
        return isPoweredUp;
    }
    //turns the power-up off after the crystal's time runs out
    private void EndPowerUp()
    {
        SetPoweredUp(false);
    }

    //destroys this object right away, no matter how much health it has
    public void Kill()
    {
        health = 0;
    }



}
