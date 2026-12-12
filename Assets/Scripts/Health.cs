using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField]
    private int maxHealth;
    private int health;

    //Sets heeakth to max when game object is spawned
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
            Destroy(this.gameObject);
        }
    }

    public void decreaseHealth(int damage)
    {
        health -= damage;
    }
}
