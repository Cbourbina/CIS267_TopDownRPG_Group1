using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int maxHealth;
    private int health;

    //Sets health to max when game object is spawned
    private void Awake()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            //death or game over
            DropLoot dropLoot = GetComponent<DropLoot>();
            if (dropLoot != null)
            {
                dropLoot.dropLoot();
            }

            Destroy(this.gameObject);
        }
    }

    public void decreaseHealth(int damage)
    {
        health -= damage;
    }
}
