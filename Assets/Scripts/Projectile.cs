using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 10f;
    //The amount of time before the projectile is destroyed
    private float projectileDuration = 3f;

    //Damage the projectile will do
    private int projectileDamage;

    //The GameObject responsible for firing the projectile
    private GameObject projectileShooter;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * projectileSpeed * Time.deltaTime);
    }

    public void initializeProjectile(int damage, GameObject shooter)
    {
        projectileDamage = damage;
        projectileShooter = shooter;
        //Destroys the projectile after its duration is up
        Destroy(this.gameObject, projectileDuration);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (projectileShooter.CompareTag("Player"))
            {
                collision.GetComponent<Health>().decreaseHealth(projectileDamage);
                Destroy(this.gameObject);
            }
        }
        if (collision.CompareTag("Player"))
        {
            if (projectileShooter.CompareTag("Enemy"))
            {
                collision.GetComponent<Health>().decreaseHealth(projectileDamage);
                Destroy(this.gameObject);
            }
        }
        if (collision.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
    }
}
